/*
 * motion.c - trapezoidal motion engine (see motion.h for the architecture).
 * No AVR headers here: compiled unchanged by the host-side tests.
 */
#include "motion.h"
#include <motion_port.h>   /* found via -I: AVR version in this dir, host version in ../tests */
#include <math.h>

motion_t motion[MOTION_MOTORS];

static int32_t *pos_reg;
static int32_t  max_lim[MOTION_MOTORS];
static int32_t  min_lim[MOTION_MOTORS];
static uint8_t        stopped_mask;
static uint8_t        no_limits_mask;   /* axes whose travel limits are suspended (homing) */
static uint8_t        held_mask;        /* axes that may not start a move (staged profile update) */

/* ------------------------------------------------------------------------ */
/* Helpers                                                                   */
/* ------------------------------------------------------------------------ */
static uint16_t period_from_speed(float v)
{
	float p = (float)MOTION_F_TICK_HZ / v;
	if (p < (float)MOTION_MIN_PERIOD_TICKS) return MOTION_MIN_PERIOD_TICKS;
	if (p > (float)MOTION_MAX_PERIOD_TICKS) return MOTION_MAX_PERIOD_TICKS;
	return (uint16_t)(p + 0.5f);
}

/* ---- fast period and square root (planner tick) -------------------------
 * Float arithmetic is software on the AVR: a divide or sqrtf costs ~470
 * cycles, an add ~160. These work on the IEEE-754 bits instead: the exponent
 * gives a shift, the top 8 mantissa bits index a 257-entry table and the other
 * 15 interpolate linearly; the rest is integer maths on the hardware multiplier. */
#include "motion_tables.h"
#if MOTION_F_TICK_HZ != 4000000UL
#error "motion_period_fast assumes a 4 MHz timer (F = 15625 * 2^8)"
#endif
/* The float's bytes (little-endian AVR and x86): exponent e = bits 30..23,
 * table index = mantissa bits 22..15, interpolation fraction = bits 14..0.
 * Read byte-wise: avr-gcc -Os turns 32-bit shifts by other than whole bytes
 * into bit-by-bit loops (~6 cycles per bit). */
typedef union { float f; uint32_t u; uint16_t w[2]; uint8_t b[4]; } fbits_t;
#define FB_EXP(q)   ((uint8_t)(((q).b[3] << 1) | ((q).b[2] >> 7)))
#define FB_IDX(q)   ((uint8_t)(((q).b[2] << 1) | ((q).b[1] >> 7)))
#define FB_FRAC(q)  ((uint16_t)((q).w[0] & 0x7FFF))

/* For floats >= 0 the bit patterns order like the values: an integer compare
 * (~10 cycles) instead of the library's float compare (~70). */
static inline uint32_t fb(float f) { fbits_t q; q.f = f; return q.u; }

/* 2x for a finite float: one more in the exponent (zero stays zero). */
static inline float twice(float f)
{
	fbits_t q; q.f = f;
	if (q.u & 0x7F800000UL) q.u += 0x800000UL;
	return q.f;
}

uint16_t motion_period_fast(float v)
{
	/* v = m * 2^(e-127), m = 1 + i/256 + ...;  F / v = 15625 * 2^8 * 2^16/m * 2^(111-e)
	 *   = 15625 * recip(m) >> (e - 119),  recip(m) = 2^16 / m = table + 1 */
	fbits_t q; q.f = v;
	uint8_t e = FB_EXP(q);                                 /* v > 0: sign bit clear */
	if (e < 127) return MOTION_MAX_PERIOD_TICKS;           /* v < 1 */
	if (e > 150) return MOTION_MIN_PERIOD_TICKS;
	uint8_t  idx = FB_IDX(q);
	uint16_t t0 = MOTION_ROM_U16(&motion_recip_tab[idx]);
	uint16_t t1 = MOTION_ROM_U16(&motion_recip_tab[idx + 1]);
	uint32_t d  = (uint32_t)(uint16_t)(t0 - t1) * FB_FRAC(q);   /* < 2^23 */
	d += 16384u;
	d += d;                                                /* (d + 2^14) >> 15 == ((d + 2^14) << 1) >> 16 */
	uint16_t r  = (uint16_t)(t0 - (uint16_t)(d >> 16));
	uint32_t x  = ((uint32_t)r + 1u) * 15625u;            /* <= 2^16 * 15625 < 2^30 */
	uint8_t  s  = (uint8_t)(e - 120);                      /* shift by e - 119: all but the last bit */
	if (s >= 16) { x >>= 16; s -= 16; }
	if (s >= 8)  { x >>= 8;  s -= 8; }
	while (s) { x >>= 1; s--; }
	x = (x + 1u) >> 1;                                     /* last bit, rounded */
	if (x < MOTION_MIN_PERIOD_TICKS) return MOTION_MIN_PERIOD_TICKS;
	if (x > MOTION_MAX_PERIOD_TICKS) return MOTION_MAX_PERIOD_TICKS;
	return (uint16_t)x;
}

float motion_sqrt_fast(float x)
{
	/* x = m * 2^E: sqrt = sqrt(m) * 2^(E/2) for even E, sqrt(2m) * 2^((E-1)/2) for odd */
	fbits_t q; q.f = x;
	uint8_t e = FB_EXP(q);
	if (e == 0 || (q.b[3] & 0x80)) return 0.0f;            /* zero, denormal or negative */
	const uint16_t *tab = motion_sqrt_tab[(e & 1) ? 0 : 1]; /* e odd <=> E = e - 127 even */
	uint8_t  idx = FB_IDX(q);
	uint16_t t0 = MOTION_ROM_U16(&tab[idx]);
	uint16_t t1 = MOTION_ROM_U16(&tab[idx + 1]);
	uint32_t d  = (uint32_t)(uint16_t)(t1 - t0) * FB_FRAC(q);   /* < 2^22 */
	d += d;
	/* 2^23 * [1, 2): interpolate straight into the 23-bit mantissa (d >> 7 == (d << 1) >> 8) */
	q.u = ((uint32_t)t0 << 8) + (d >> 8) - 0x800000UL;
	uint8_t eo = (uint8_t)(((uint16_t)e + 127u) >> 1);    /* 127 + floor(E / 2) */
	q.b[2] = (uint8_t)((q.b[2] & 0x7F) | (uint8_t)(eo << 7));
	q.b[3] = (uint8_t)(eo >> 1);
	return q.f;
}

float motion_recip_fast(float x)
{
	/* x = m * 2^E (x > 0): 1/x = (2^16/m) * 2^(-E-16) = (table + 1) * 2^(-E-16) */
	fbits_t q; q.f = x;
	uint8_t e = FB_EXP(q);
	if (e == 0 || e > 252 || (q.b[3] & 0x80)) return 0.0f;   /* zero, huge or negative: not used */
	uint8_t  idx = FB_IDX(q);
	uint16_t t0 = MOTION_ROM_U16(&motion_recip_tab[idx]);
	uint16_t t1 = MOTION_ROM_U16(&motion_recip_tab[idx + 1]);
	uint32_t d  = (uint32_t)(uint16_t)(t0 - t1) * FB_FRAC(q);   /* < 2^23 */
	d += d;
	/* r = 2^24 / m, in (2^23, 2^24]: 1/x = (r / 2^23) * 2^(-1-E), exponent field 253 - e */
	uint32_t r  = (((uint32_t)t0 + 1u) << 8) - (d >> 8);
	uint8_t  eo = (uint8_t)(253 - e);
	if (r >= 0x1000000UL) { r >>= 1; eo++; }              /* m == 1 exactly: 1/x = 2^-E */
	q.u = r - 0x800000UL;                                  /* 23-bit mantissa */
	q.b[2] = (uint8_t)((q.b[2] & 0x7F) | (uint8_t)(eo << 7));
	q.b[3] = (uint8_t)(eo >> 1);
	return q.f;
}

static uint16_t cost_of(float vmax)
{
	/* permille of CPU: vmax [pulses/s] * cost [ns] / 1e6 */
	float c = vmax * (float)MOTION_ISR_COST_NS * 1e-6f;
	if (c > 1000.0f) c = 1000.0f;
	return (uint16_t)(c + 0.5f);
}

static uint32_t read_remaining(uint8_t i)
{
	uint32_t r;
	MOTION_ATOMIC() { r = motion[i].remaining; }
	return r;
}

static int32_t position_now(uint8_t i, uint32_t remaining)
{
	motion_t *m = &motion[i];
	int32_t done = (int32_t)(m->total - remaining);
	return m->dir_positive ? m->start_pos + done : m->start_pos - done;
}

static void write_pos(uint8_t i, int32_t p)
{
	MOTION_ATOMIC() { pos_reg[i] = p; }
}

/* Pulses available before hitting the travel limit in the given direction
 * (reaching the limit exactly is allowed). INT32_MAX when the limit is off. */
static int32_t room_to_limit(uint8_t i, int32_t from_pos, bool positive)
{
	if (no_limits_mask & (1u << i)) return INT32_MAX;
	int32_t lim = positive ? max_lim[i] : min_lim[i];
	if (lim == 0) return INT32_MAX;
	int32_t room = positive ? lim - from_pos : from_pos - lim;
	return room < 0 ? 0 : room;
}

/* Pulses needed to decelerate from v to v0 at a, plus one planner tick of travel. */
static float stop_distance(const motion_t *m)
{
	return (m->v * m->v - m->v0 * m->v0) * m->inv_2a + m->v * MOTION_DT_S;
}

/* Re-derive the accelerating state (sd, sd_step) from the current speed. */
static void resync_accel(motion_t *m)
{
	m->sd = stop_distance(m);
	m->sd_step = m->v * MOTION_DT_S + 1.5f * m->k1;
}

/* ------------------------------------------------------------------------ */
/* Configuration                                                             */
/* ------------------------------------------------------------------------ */
void motion_init(int32_t *pos)
{
	pos_reg = pos;
	stopped_mask = 0;
	no_limits_mask = 0;
	held_mask = 0;
	for (uint8_t i = 0; i < MOTION_MOTORS; i++) {
		motion_t *m = &motion[i];
		max_lim[i] = 0; min_lim[i] = 0;
		m->remaining = 0; m->stop_req = 0; m->stopped = 0;
		m->running = 0; m->dir_positive = 1; m->decel = 0;
		m->total = 0; m->start_pos = 0;
		m->jog = 0; m->jog_pending = 0; m->jog_dir_positive = 1; m->jog_v = 0.0f;
		m->a = 0.0f;   /* forces a full profile update */
		motion_set_profile_us(i, 250, 2000, motion_legacy_accel(250, 2000, 10));
	}
}

void motion_set_limits(uint8_t i, int32_t minl, int32_t maxl)
{
	min_lim[i] = minl; max_lim[i] = maxl;
}

void motion_ignore_limits(uint8_t i, bool ignore)
{
	if (ignore) no_limits_mask |= (uint8_t)(1u << i);
	else        no_limits_mask &= (uint8_t)~(1u << i);
}

/* Recompute only what changed: homing changes vmax at every leg (and runs in
 * the planner's slot), and a full update costs several float divides. */
static void apply_profile(uint8_t i, float v0, float vmax, float a,
                          uint16_t per_v0, uint16_t per_vmax, uint16_t cost)
{
	motion_t *m = &motion[i];
	bool a_new    = fb(a) != fb(m->a);
	bool v0_new   = a_new || fb(v0) != fb(m->v0);
	bool vmax_new = v0_new || fb(vmax) != fb(m->vmax);
	if (!vmax_new) return;
	if (a_new) {
		m->a      = a;
		m->adt    = a * MOTION_DT_S;
		m->inv_2a = 0.5f * motion_recip_fast(a);
		m->k1     = m->adt * MOTION_DT_S;
	}
	if (v0_new) {
		m->v0     = v0;
		m->dec_k  = m->adt * m->adt + v0 * v0;
		/* At v0: sd = v0 dt. Each accelerating tick (v -> v + adt) adds
		 * sd_step = v dt + 1.5 a dt^2 to sd, and sd_step itself grows by a dt^2. */
		m->sd0    = v0 * MOTION_DT_S;
		m->step0  = m->sd0 + 1.5f * m->k1;
		m->per_v0 = per_v0 ? per_v0 : motion_period_fast(v0);
	}
	m->vmax = vmax;
	m->per_vmax = per_vmax;
	/* constant while cruising at vmax: decelerate once remaining <= floor(sd(vmax)) */
	float trig = (vmax * vmax - v0 * v0) * m->inv_2a + vmax * MOTION_DT_S;
	m->cruise_trigger = trig > 4.0e9f ? 4000000000UL : (uint32_t)trig;
	m->cost_permille = cost;
	m->cruising = 0;   /* re-plan from the next tick */
	if (m->running && !m->jog) resync_accel(m);
}

/* v < w for floats, any sign: as signed integers, the bit patterns of
 * non-negative floats order like the values and negative ones sort below. */
static inline bool flt(float v, float w) { return (int32_t)fb(v) < (int32_t)fb(w); }

void motion_set_profile(uint8_t i, float v0, float vmax, float a)
{
	if (flt(v0, 1.0f)) v0 = 1.0f;
	if (flt(vmax, v0)) vmax = v0;
	if (flt(a, 1.0f)) a = 1.0f;
	apply_profile(i, v0, vmax, a, 0, motion_period_fast(vmax), cost_of(vmax));
}

static uint16_t period_of_us(uint16_t us)
{
	uint32_t p = (uint32_t)us * (MOTION_F_TICK_HZ / 1000000UL);   /* exact */
	if (p < MOTION_MIN_PERIOD_TICKS) return MOTION_MIN_PERIOD_TICKS;
	if (p > MOTION_MAX_PERIOD_TICKS) return MOTION_MAX_PERIOD_TICKS;
	return (uint16_t)p;
}

static float speed_of_us(uint16_t us) { return 1.0e6f * motion_recip_fast((float)us); }

static uint16_t cost_of_us(uint16_t us)   /* = cost_of(1e6 / us), integer */
{
	uint16_t cost = (uint16_t)((MOTION_ISR_COST_NS + us / 2u) / us);
	return cost > 1000 ? 1000 : cost;
}

void motion_set_profile_us(uint8_t i, uint16_t nominal_us, uint16_t start_us, uint32_t accel)
{
	if (nominal_us == 0) nominal_us = 1;
	if (start_us == 0) start_us = 1;
	if (nominal_us > start_us) nominal_us = start_us;   /* vmax >= v0 */
	float a = (float)accel;
	if (flt(a, 1.0f)) a = 1.0f;
	apply_profile(i, speed_of_us(start_us), speed_of_us(nominal_us), a,
	              period_of_us(start_us), period_of_us(nominal_us), cost_of_us(nominal_us));
}

void motion_set_speed_us(uint8_t i, float v0, uint16_t nominal_us, float a)
{
	if (nominal_us == 0) nominal_us = 1;
	float vmax = speed_of_us(nominal_us);
	uint16_t per_vmax = period_of_us(nominal_us);
	if (flt(v0, 1.0f)) v0 = 1.0f;
	if (flt(a, 1.0f)) a = 1.0f;
	uint16_t per_v0 = 0;                                 /* computed if v0 changed */
	if (flt(vmax, v0)) { v0 = vmax; per_v0 = per_vmax; } /* never start faster than vmax */
	apply_profile(i, v0, vmax, a, per_v0, per_vmax, cost_of_us(nominal_us));
}

uint16_t motion_cost_us(uint16_t us) { return cost_of_us(us ? us : 1); }

/* ---- staged profile updates (motion.h) ------------------------------------
 * The same arithmetic as apply_profile(), in steps of at most ~1300 cycles:
 *   begin: inputs, what changed      1: acceleration part
 *   2: start speed part              3: cruise speed part (deceleration point)
 *   4: commit to the motor, re-plan an accelerating move from its current speed */
static struct {
	uint8_t  motor;                  /* 0xFF: idle */
	uint8_t  step;
	uint8_t  a_new, v0_new;
	float    v0, vmax, a;
	uint16_t per_v0, per_vmax, cost;
	float    adt, inv_2a, k1, dec_k, sd0, step0;
	uint32_t trig;
} stg = { 0xFF, 0, 0, 0, 0.0f, 0.0f, 0.0f, 0, 0, 0, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f, 0 };

static bool stage_begin(uint8_t i, float v0, float vmax, float a,
                        uint16_t per_v0, uint16_t per_vmax, uint16_t cost)
{
	if (stg.motor != 0xFF) return false;
	motion_t *m = &motion[i];
	bool a_new  = fb(a) != fb(m->a);
	bool v0_new = a_new || fb(v0) != fb(m->v0);
	if (!v0_new && fb(vmax) == fb(m->vmax)) return true;   /* nothing to do */
	stg.motor = i; stg.step = 1;
	stg.a_new = a_new; stg.v0_new = v0_new;
	stg.v0 = v0; stg.vmax = vmax; stg.a = a;
	stg.per_v0 = per_v0; stg.per_vmax = per_vmax; stg.cost = cost;
	if (cost > m->cost_permille) m->cost_permille = cost;  /* admission: the larger until committed */
	return true;
}

bool motion_stage_begin(uint8_t i, float v0, float vmax, float a)
{
	if (flt(v0, 1.0f)) v0 = 1.0f;
	if (flt(vmax, v0)) vmax = v0;
	if (flt(a, 1.0f)) a = 1.0f;
	return stage_begin(i, v0, vmax, a, 0, 0, cost_of(vmax));
}

bool motion_stage_begin_us(uint8_t i, uint16_t nominal_us, uint16_t start_us, uint32_t accel)
{
	if (stg.motor != 0xFF) return false;
	if (nominal_us == 0) nominal_us = 1;
	if (start_us == 0) start_us = 1;
	if (nominal_us > start_us) nominal_us = start_us;
	float a = (float)accel;
	if (flt(a, 1.0f)) a = 1.0f;
	motion_t *m = &motion[i];
	uint16_t per_v0 = period_of_us(start_us), per_vmax = period_of_us(nominal_us);
	/* same period as now: same speed, no reciprocal needed */
	float v0   = per_v0   == m->per_v0   ? m->v0   : speed_of_us(start_us);
	float vmax = per_vmax == m->per_vmax ? m->vmax : speed_of_us(nominal_us);
	return stage_begin(i, v0, vmax, a, per_v0, per_vmax, cost_of_us(nominal_us));
}

bool motion_stage_busy(void) { return stg.motor != 0xFF; }

uint8_t motion_stage_step(void)
{
	uint8_t i = stg.motor;
	if (i == 0xFF) return 0xFF;
	motion_t *m = &motion[i];
	switch (stg.step) {
	case 1:
		if (stg.a_new) {
			stg.adt    = stg.a * MOTION_DT_S;
			stg.inv_2a = 0.5f * motion_recip_fast(stg.a);
			stg.k1     = stg.adt * MOTION_DT_S;
		} else {
			stg.adt = m->adt; stg.inv_2a = m->inv_2a; stg.k1 = m->k1;
		}
		break;
	case 2:
		if (stg.v0_new) {
			stg.dec_k = stg.adt * stg.adt + stg.v0 * stg.v0;
			stg.sd0   = stg.v0 * MOTION_DT_S;
			stg.step0 = stg.sd0 + 1.5f * stg.k1;
			if (!stg.per_v0) stg.per_v0 = motion_period_fast(stg.v0);
		} else {
			stg.dec_k = m->dec_k; stg.sd0 = m->sd0; stg.step0 = m->step0; stg.per_v0 = m->per_v0;
		}
		break;
	case 3: {
		float trig = (stg.vmax * stg.vmax - stg.v0 * stg.v0) * stg.inv_2a + stg.vmax * MOTION_DT_S;
		stg.trig = trig > 4.0e9f ? 4000000000UL : (uint32_t)trig;
		if (!stg.per_vmax) stg.per_vmax = motion_period_fast(stg.vmax);
		break;
	}
	default:   /* commit: everything the planner reads changes here, in one go */
		m->a = stg.a; m->adt = stg.adt; m->inv_2a = stg.inv_2a; m->k1 = stg.k1;
		m->v0 = stg.v0; m->dec_k = stg.dec_k; m->sd0 = stg.sd0; m->step0 = stg.step0;
		m->per_v0 = stg.per_v0;
		m->vmax = stg.vmax; m->per_vmax = stg.per_vmax; m->cruise_trigger = stg.trig;
		m->cost_permille = stg.cost;
		m->cruising = 0;
		if (m->running && !m->jog) resync_accel(m);
		stg.motor = 0xFF;
		return i;
	}
	stg.step++;
	return 0xFF;
}

void motion_hold(uint8_t i, bool hold)
{
	if (hold) held_mask |= (uint8_t)(1u << i);
	else      held_mask &= (uint8_t)~(1u << i);
}

uint32_t motion_legacy_accel(uint16_t nominal_us, uint16_t start_us, uint16_t dp_us)
{
	/* Old ramp: interval decreases by dp_us per pulse from start_us to nominal_us.
	 * n pulses take T = sum of intervals = n * (start + nominal) / 2 (arithmetic series).
	 * Equivalent constant acceleration: (vmax - v0) / T. With n = (start - nominal) / dp
	 * (at least 1) this reduces to
	 *   a = 2e12 * min(dp, start - nominal) / (nominal * start * (start + nominal)),
	 * one float divide (it runs as a staged step, stepper_control.c). */
	if (dp_us == 0 || start_us <= nominal_us || nominal_us == 0) return 1;
	uint16_t d = start_us - nominal_us;
	if (dp_us < d) d = dp_us;
	uint32_t ns = (uint32_t)nominal_us * start_us;
	float a = (2e12f * (float)d) / ((float)ns * (float)((uint32_t)start_us + nominal_us));
	if (a < 1.0f) a = 1.0f;
	if (a > 4e9f) a = 4e9f;
	return (uint32_t)a;
}

/* ------------------------------------------------------------------------ */
/* Admission control                                                         */
/* ------------------------------------------------------------------------ */
uint16_t motion_cost_permille(float v) { return cost_of(v); }

void motion_load_add(motion_load_t *l, uint16_t cost_permille)
{
	l->isr_permille = (uint16_t)(l->isr_permille + cost_permille);
	if (cost_permille > l->max_cost) l->max_cost = cost_permille;
	l->moving++;
}

void motion_load_running(motion_load_t *l, uint8_t exclude_mask)
{
	l->isr_permille = 0; l->max_cost = 0; l->moving = 0;
	l->homing = no_limits_mask != 0;   /* homing axes run with their limits suspended */
	for (uint8_t k = 0; k < MOTION_MOTORS; k++) {
		uint8_t bit = (uint8_t)(1u << k);
		/* a held motor (staged profile update) usually has a move waiting for it */
		if ((exclude_mask & bit) || !(motion[k].running || (held_mask & bit))) continue;
		motion_load_add(l, motion[k].jog ? cost_of(motion[k].jog_v) : motion[k].cost_permille);
	}
}

bool motion_load_fits(const motion_load_t *l)
{
	if (l->moving == 0) return true;
	if (l->isr_permille >= 1000) return false;
	/* 1. slot: (BASE + n*PER) / (1 - load) <= MAX */
	uint32_t need = (uint32_t)(MOTION_SLOT_BASE_US + (l->homing ? MOTION_SLOT_HOMING_US : 0)
	                           + (uint16_t)l->moving * MOTION_SLOT_PER_MOTOR_US) * 1000u;
	if (need > (uint32_t)MOTION_SLOT_MAX_US * (1000u - l->isr_permille)) return false;
	/* 2. pulse latency: period >= 1.25 * wait. With cost = 1e6 * ISR / (period * 1e3)
	 *    permille, period = 1e3 * ISR / cost, so: cost * wait * 5 <= 4000 * ISR. */
	uint32_t wait_ns = (uint32_t)(l->moving - 1) * MOTION_ISR_COST_NS + MOTION_LATENCY_FIXED_NS;
	return (uint32_t)l->max_cost * wait_ns * 5u <= 4000UL * MOTION_ISR_COST_NS;
}

/* Would motor i, at step interrupt cost `cost`, fit next to the others moving now? */
static bool fits_with(uint8_t i, uint16_t cost)
{
	motion_load_t l;
	motion_load_running(&l, (uint8_t)(1u << i));
	motion_load_add(&l, cost);
	return motion_load_fits(&l);
}

bool motion_admit_mask(uint8_t mask)
{
	motion_load_t l;
	motion_load_running(&l, mask);
	for (uint8_t k = 0; k < MOTION_MOTORS; k++) {
		if (!(mask & (1u << k))) continue;
		if (motion[k].jog || motion[k].jog_pending) return false;
		motion_load_add(&l, motion[k].cost_permille);
	}
	return motion_load_fits(&l);
}

void motion_raise_cost(uint8_t i, uint16_t cost)
{
	if (cost > motion[i].cost_permille) motion[i].cost_permille = cost;
}

bool motion_admit_cost(uint8_t i, uint16_t cost)
{
	if (motion[i].jog || motion[i].jog_pending) return false;
	return fits_with(i, cost);
}

bool motion_admit(uint8_t i)
{
	if (motion[i].jog || motion[i].jog_pending) return false;   /* positioning moves wait for the jog to end */
	return fits_with(i, motion[i].cost_permille);
}

/* ------------------------------------------------------------------------ */
/* Start / stop                                                              */
/* ------------------------------------------------------------------------ */
static void launch(uint8_t i, uint32_t pulses, bool positive, bool jog)
{
	motion_t *m = &motion[i];
	int32_t p = pos_reg[i];
	int32_t room = room_to_limit(i, p, positive);
	if ((int32_t)pulses > room) pulses = (uint32_t)room;
	if (pulses == 0) {
		stopped_mask |= (uint8_t)(1u << i);   /* nothing to do: report "stopped" */
		return;
	}
	m->dir_positive = positive;
	m->start_pos = p;
	m->total = pulses;
	m->jog = jog;
	m->v = jog ? m->jog_v : m->v0;
	m->decel = 0;
	m->cruising = 0;
	m->stopped = 0;
	m->stop_req = 0;
	m->sd = m->sd0;
	m->sd_step = m->step0;
	m->period_ticks = jog ? period_from_speed(m->v) : m->per_v0;
	MOTION_ATOMIC() { m->remaining = pulses; }
	m->running = 1;
	motion_hal_start(i, m->period_ticks, positive);
	motion_hal_led(i, true);
}

void motion_request_stop(uint8_t i)
{
	motion_t *m = &motion[i];
	if (motion_hal_timer_running(i)) {
		m->stop_req = 1;   /* the step ISR completes the stop at the next pulse */
	}
	m->running = 0;
}

bool motion_jog(uint8_t i, float v, bool positive)
{
	motion_t *m = &motion[i];
	if (v < 1.0f) v = 1.0f;
	if (!fits_with(i, cost_of(v))) return false;
	m->jog_v = v;
	m->jog_dir_positive = positive;
	m->jog_pending = 1;
	return true;
}

void motion_jog_stop(uint8_t i)
{
	motion[i].jog_pending = 0;
	if (motion[i].jog) motion_request_stop(i);
}

bool motion_is_jogging(uint8_t i) { return motion[i].jog != 0 || motion[i].jog_pending != 0; }

bool motion_is_running(uint8_t i) { return motion[i].running != 0; }

bool motion_is_idle(uint8_t i)
{
	return !motion[i].running && !motion_hal_timer_running(i) && !motion[i].stopped
	       && !(held_mask & (1u << i));
}

void motion_set_position(uint8_t i, int32_t p)
{
	motion_t *m = &motion[i];
	MOTION_ATOMIC() {
		if (m->running) {
			int32_t done = (int32_t)(m->total - m->remaining);
			m->start_pos = m->dir_positive ? p - done : p + done;
		}
		pos_reg[i] = p;
	}
}

int32_t motion_request(uint8_t i, int32_t steps)
{
	motion_t *m = &motion[i];
	if (steps == 0) return 0;
	if (m->jog || m->jog_pending) return steps;   /* wait for the jog to end */

	if (!m->running) {
		if (held_mask & (1u << i)) return steps;   /* profile update in progress: retry later */
		if (!motion_hal_timer_running(i)) {
			launch(i, steps > 0 ? (uint32_t)steps : (uint32_t)(-steps), steps > 0, false);
			return 0;
		}
		return steps;   /* a stop is still completing; try again next tick */
	}

	bool same_dir = (steps > 0) == (m->dir_positive != 0);
	uint32_t n = steps > 0 ? (uint32_t)steps : (uint32_t)(-steps);
	uint32_t r = read_remaining(i);

	if (same_dir) {
		int32_t room = room_to_limit(i, position_now(i, r), m->dir_positive);
		uint32_t add = n;
		if ((int32_t)r + (int32_t)add > room) add = (uint32_t)(room - (int32_t)r);
		if (add == 0) return 0;
		MOTION_ATOMIC() {
			m->remaining += add;
		}
		m->total += add;
		if (m->decel) {    /* re-evaluate deceleration against the new distance */
			m->decel = 0;
			resync_accel(m);
		}
		return 0;
	}

	/* Opposite direction: shorten the current move, never below the stopping distance. */
	uint32_t d_stop = (uint32_t)(stop_distance(m) + 1.0f);
	if (r <= d_stop) return steps;                 /* already stopping: re-issue later */
	uint32_t can_cut = r - d_stop;
	uint32_t cut = n < can_cut ? n : can_cut;
	MOTION_ATOMIC() {
		m->remaining -= cut;
	}
	m->total -= cut;
	if (cut == n) return 0;
	return steps > 0 ? steps - (int32_t)cut : steps + (int32_t)cut;
}

/* ------------------------------------------------------------------------ */
/* Planner                                                                   */
/* ------------------------------------------------------------------------ */
static void finish(uint8_t i)
{
	motion_t *m = &motion[i];
	uint32_t r;
	MOTION_ATOMIC() { r = m->remaining; m->stopped = 0; m->stop_req = 0; }
	write_pos(i, position_now(i, r));
	m->running = 0;
	m->jog = 0;
	motion_hal_led(i, false);
	stopped_mask |= (uint8_t)(1u << i);
}

void motion_tick_1ms(void)
{
	for (uint8_t i = 0; i < MOTION_MOTORS; i++) {
		motion_t *m = &motion[i];

		if (m->stopped) { finish(i); continue; }

		if (m->jog_pending) {
			if (!m->running) {
				if (!motion_hal_timer_running(i) && !(held_mask & (1u << i))) {
					m->jog_pending = 0;
					launch(i, (uint32_t)INT32_MAX, m->jog_dir_positive != 0, true);
				}
			} else if (m->jog && (m->dir_positive != 0) == (m->jog_dir_positive != 0)) {
				m->jog_pending = 0;            /* same direction: just change speed */
			} else {
				motion_request_stop(i);        /* reverse or interrupt a positioning move */
				continue;
			}
		}
		if (!m->running) continue;

		uint32_t r = read_remaining(i);
		int32_t p = position_now(i, r);
		write_pos(i, p);

		/* Travel limits can change while moving: keep the target inside. */
		int32_t room = room_to_limit(i, p, m->dir_positive);
		if ((int32_t)r > room) {
			uint32_t cut = r - (uint32_t)room;
			MOTION_ATOMIC() { m->remaining -= cut; }
			m->total -= cut;
			r = (uint32_t)room;
			if (r == 0) { motion_request_stop(i); continue; }
		}

		/* Constant speed costs no float maths: the period is already set, and the
		 * deceleration point (fixed while v = vmax) was computed once on reaching
		 * cruise. Ramping motors pay for the arithmetic below; see motion.h. */
		uint16_t per = m->period_ticks;
		if (m->jog) {
			if (m->cruising && m->v == m->jog_v) continue;   /* jog speed unchanged */
			m->v = m->jog_v;
			m->cruising = 1;
			per = period_from_speed(m->v);                   /* once per speed change */
		} else if (m->cruising) {
			if (r > m->cruise_trigger) continue;              /* trigger precomputed per profile */
			m->cruising = 0;
			m->decel = 1;
		} else if (!m->decel) {
			/* sd = stop distance from v, kept up to date by additions (no multiplies) */
			if (fb((float)r) <= fb(m->sd)) {                 /* both >= 0 */
				m->decel = 1;
			} else {
				m->v += m->adt;
				if (fb(m->v) >= fb(m->vmax)) {
					m->v = m->vmax;
					m->cruising = 1;
					per = m->per_vmax;
				} else {
					m->sd += m->sd_step;
					m->sd_step += m->k1;
					per = motion_period_fast(m->v);
					if (per < m->per_vmax) per = m->per_vmax;
				}
			}
		}
		if (!m->jog && m->decel) {
			/* Speed v to hold for this tick such that, after travelling v*dt,
			 * the distance left equals the stopping distance from v:
			 *   r - v*dt = (v^2 - v0^2) / (2a)
			 * Solving the quadratic gives a smooth ramp that lands on v0. */
			float v = motion_sqrt_fast(m->dec_k + twice(m->a * (float)r)) - m->adt;   /* > 0: dec_k > adt^2 */
			if (fb(v) <= fb(m->v0)) {
				m->v = m->v0;
				per = m->per_v0;
			} else {
				m->v = v;
				per = motion_period_fast(v);
				if (per > m->per_v0) per = m->per_v0;
			}
		}

		if (per != m->period_ticks) {
			m->period_ticks = per;
			motion_hal_set_period(i, per);
		}
	}
}

uint8_t motion_take_stopped_mask(void)
{
	uint8_t mask;
	MOTION_ATOMIC() { mask = stopped_mask; stopped_mask = 0; }
	return mask;
}
