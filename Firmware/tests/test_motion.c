/* Host-side tests of the motion engine against a simulated pulse timer. */
#include "sim_hal.h"
#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <math.h>

static int failures = 0, checks = 0;
#define CHECK(cond, ...) do { checks++; if (!(cond)) { failures++; printf("  FAIL %s:%d: ", __FILE__, __LINE__); printf(__VA_ARGS__); printf("\n"); } } while (0)

static int32_t pos[MOTION_MOTORS];

static void reset_all(void)
{
	memset(pos, 0, sizeof pos);
	sim_reset();
	motion_init(pos);
	homing_init();
	motion_take_stopped_mask();
}

/* Run until motor i is idle; returns elapsed ms (or -1 on timeout). */
static int run_until_idle(uint8_t i, int max_ms)
{
	for (int ms = 0; ms < max_ms; ms++) {
		sim_run_ms(1);
		if (motion_is_idle(i)) return ms + 1;
	}
	return -1;
}

static uint16_t period_of(float v) { float p = (float)MOTION_F_TICK_HZ / v; return (uint16_t)(p + 0.5f); }

/* --- per-pulse recorder for profile checks --- */
#define MAXREC 200000
static double rec_t[MAXREC]; static uint16_t rec_per[MAXREC]; static int rec_n;
static void recorder(uint8_t i, double t, uint16_t per) { if (i == 0 && rec_n < MAXREC) { rec_t[rec_n] = t; rec_per[rec_n] = per; rec_n++; } }

static void test_exact_counts(void)
{
	printf("exact pulse counts\n");
	const int32_t cases[] = {1, -1, 2, 10, -10, 1000, 100000, -4321};
	for (size_t c = 0; c < sizeof cases / sizeof cases[0]; c++) {
		reset_all();
		motion_set_profile(0, 800.0f, 80000.0f, 2.0e6f);     /* 1 -> 100 mm/s @ 1.25 um, 2.5 m/s^2 */
		int32_t left = motion_request(0, cases[c]);
		CHECK(left == 0, "request %d returned leftover %d", cases[c], left);
		int ms = run_until_idle(0, 20000);
		CHECK(ms > 0, "move %d did not finish", cases[c]);
		CHECK(sim[0].hw_position == cases[c], "move %d: hardware emitted %d pulses", cases[c], sim[0].hw_position);
		CHECK(pos[0] == cases[c], "move %d: position register %d", cases[c], pos[0]);
		CHECK(motion_take_stopped_mask() == 1, "move %d: stopped mask", cases[c]);
		CHECK(sim[0].min_per >= MOTION_MIN_PERIOD_TICKS, "period below floor");
	}
}

static void test_trapezoid_shape(void)
{
	printf("trapezoid and triangle profiles\n");
	reset_all();
	float v0 = 800.0f, vmax = 80000.0f, a = 2.0e6f;
	motion_set_profile(0, v0, vmax, a);
	rec_n = 0; sim_on_pulse = recorder;
	motion_request(0, 12000);                                  /* 15 mm */
	int ms = run_until_idle(0, 5000);
	sim_on_pulse = 0;
	CHECK(ms > 0, "long move did not finish");
	CHECK(sim[0].min_per == period_of(vmax), "did not reach vmax: min period %u vs %u", sim[0].min_per, period_of(vmax));
	/* first pulse at v0, last pulses no faster than v0 + one planner quantum */
	CHECK(rec_per[0] == period_of(v0), "first period %u (v0 period %u)", rec_per[0], period_of(v0));
	CHECK(rec_per[rec_n - 1] >= period_of(v0 + a * MOTION_DT_S), "terminal period %u too short (limit %u)", rec_per[rec_n - 1], period_of(v0 + a * MOTION_DT_S));
	/* monotonic: periods never increase before the minimum, never decrease after it */
	int imin = 0; for (int k = 0; k < rec_n; k++) if (rec_per[k] < rec_per[imin]) imin = k;
	int bad = 0;
	for (int k = 1; k < imin; k++) if (rec_per[k] > rec_per[k-1]) bad++;
	for (int k = imin + 1; k < rec_n; k++) if (rec_per[k] < rec_per[k-1]) bad++;
	CHECK(bad == 0, "%d non-monotonic period changes", bad);
	/* ideal trapezoid time: t = (vmax-v0)/a * 2 + (d - 2*d_ramp)/vmax */
	double d_ramp = (vmax*vmax - v0*v0) / (2*a);
	double t_ideal = 2*(vmax - v0)/a + (12000 - 2*d_ramp)/vmax;
	double t_sim = rec_t[rec_n-1] - rec_t[0];
	CHECK(fabs(t_sim - t_ideal) < 0.012, "move time %.1f ms vs ideal %.1f ms", t_sim*1e3, t_ideal*1e3);
	/* write a profile CSV for plotting */
	FILE *f = fopen("build/profile.csv", "w");
	if (f) { fprintf(f, "t_s,period_ticks,speed_pulses_s\n"); for (int k = 0; k < rec_n; k++) fprintf(f, "%.7f,%u,%.1f\n", rec_t[k], rec_per[k], (double)MOTION_F_TICK_HZ / rec_per[k]); fclose(f); }

	/* short move: triangle, must not reach vmax but must still land exactly */
	reset_all();
	motion_set_profile(0, v0, vmax, a);
	motion_request(0, 800);                                    /* 1 mm */
	ms = run_until_idle(0, 5000);
	CHECK(ms > 0 && sim[0].hw_position == 800 && pos[0] == 800, "short move landed at %d", sim[0].hw_position);
	CHECK(sim[0].min_per > period_of(vmax), "short move should not reach vmax (min per %u)", sim[0].min_per);
}

static void test_limits(void)
{
	printf("travel limits\n");
	reset_all();
	motion_set_profile(0, 800.0f, 80000.0f, 2.0e6f);
	motion_set_limits(0, 0, 5000);
	motion_request(0, 20000);
	int ms = run_until_idle(0, 5000);
	CHECK(ms > 0 && pos[0] == 5000 && sim[0].hw_position == 5000, "max limit: ended at %d", pos[0]);
	/* min limit going negative from 5000 */
	motion_set_limits(0, -100, 5000);
	motion_request(0, -20000);
	ms = run_until_idle(0, 5000);
	CHECK(ms > 0 && pos[0] == -100 && sim[0].hw_position == -100, "min limit: ended at %d", pos[0]);
	/* limit tightened mid-move: must stop at or before the new limit */
	reset_all();
	motion_set_profile(0, 800.0f, 20000.0f, 2.0e5f);
	motion_request(0, 20000);
	sim_run_ms(50);
	int32_t p_mid = pos[0];
	motion_set_limits(0, 0, p_mid + 2000);
	ms = run_until_idle(0, 5000);
	CHECK(ms > 0 && pos[0] <= p_mid + 2000 && sim[0].hw_position == pos[0], "tightened limit: ended at %d (limit %d)", pos[0], p_mid + 2000);
	/* already at the limit: request is a no-op but still reports stopped */
	reset_all(); motion_set_limits(0, 0, 10); pos[0] = 10;
	CHECK(motion_request(0, 5) == 0, "at-limit request leftover");
	sim_run_ms(2);
	CHECK(motion_take_stopped_mask() == 1 && sim[0].pulses == 0, "at-limit request emitted %u pulses", sim[0].pulses);
}

static bool fits(uint16_t isr, uint16_t max_cost, uint8_t n)
{
	motion_load_t l = { isr, max_cost, n, 0 };
	return motion_load_fits(&l);
}

static void test_admission(void)
{
	printf("admission control\n");
	reset_all();
	motion_set_profile_us(0, 10, 2000, 2000000);     /* 100k pulses/s: cost 260 */
	motion_set_profile_us(1, 10, 2000, 2000000);     /* cost 260 */
	motion_set_profile_us(2, 100, 2000, 50000);      /* 10k: cost 26 */
	CHECK(motion[0].cost_permille == 260, "cost0 %u", motion[0].cost_permille);
	CHECK(motion_admit(0), "fast axis alone must be admitted");
	motion_request(0, 50000);
	CHECK(motion_admit(1), "second axis at 10 us admitted (load 520)");
	motion_request(1, 50000);
	CHECK(!motion_admit(2), "slow third axis refused next to two at 10 us (load 546, 3 motors)");
	run_until_idle(0, 5000);
	CHECK(motion_admit(2), "slow axis admitted once one fast axis has stopped");
	/* Edges (motion.h): N motors at P us, all admitted up to the last, which is
	 * refused when `last_ok` is false. 3 motors fit up to load 473, 4 up to 368. */
	static const struct { uint8_t n; uint16_t us; bool last_ok; const char *why; } edge[] = {
		{ 2, 10, true,  "2 x 10 us: load 520" },
		{ 3, 25, true,  "3 x 25 us: load 312" },
		{ 3, 20, true,  "3 x 20 us: load 390" },
		{ 3, 17, true,  "3 x 17 us: load 459" },
		{ 3, 16, false, "3 x 16 us: load 489" },
		{ 4, 50, true,  "4 x 50 us: load 208" },
		{ 4, 29, true,  "4 x 29 us: load 360" },
		{ 4, 28, false, "4 x 28 us: load 372" },
	};
	for (unsigned e = 0; e < sizeof edge / sizeof edge[0]; e++) {
		reset_all();
		for (int i = 0; i < edge[e].n; i++) motion_set_profile_us(i, edge[e].us, 2000, 1000000);
		for (int i = 0; i + 1 < edge[e].n; i++) { CHECK(motion_admit(i), "%s: motor %d", edge[e].why, i); motion_request(i, 1000); }
		CHECK(motion_admit(edge[e].n - 1) == edge[e].last_ok, "%s: last motor", edge[e].why);
	}
	/* the slot budget follows the number of motors, so a slow fourth motor is
	 * refused next to three that fit on their own */
	reset_all();
	for (int i = 0; i < 3; i++) { motion_set_profile_us(i, 20, 2000, 1000000); CHECK(motion_admit(i), "3 x 20 us"); motion_request(i, 1000); }
	motion_set_profile_us(3, 10000, 10000, 1000000);   /* 100 pulses/s: ISR cost 0 */
	CHECK(!motion_admit(3), "4th motor refused on the slot budget alone (load 390 > 368)");
	/* the two rules on their own */
	CHECK(fits(368, 92, 4) && !fits(369, 92, 4), "4-motor slot edge");
	CHECK(fits(473, 158, 3) && !fits(474, 158, 3), "3-motor slot edge");
	CHECK(fits(300, 239, 3) && !fits(300, 240, 3), "pulse latency edge: 3 motors, fastest at ~10.9 us");
	CHECK(fits(520, 260, 2), "2 x 10 us within the latency rule");
	CHECK(fits(0, 0, 0), "nothing moving");

	/* array registers: motors starting together are admitted together */
	reset_all();
	for (int i = 0; i < 4; i++) motion_set_profile_us(i, 10, 2000, 1000000);
	for (int i = 0; i < 4; i++) CHECK(motion_admit(i), "each motor at 10 us alone fits (motor %d)", i);
	CHECK(!motion_admit_mask(0x0F), "four at 10 us together refused");
	CHECK(motion_admit_mask(0x03), "two at 10 us together admitted");
	for (int i = 0; i < 4; i++) motion_set_profile_us(i, 50, 2000, 1000000);
	CHECK(motion_admit_mask(0x0F), "four at 50 us together admitted");
	motion_request(0, 1000);
	motion_set_profile_us(1, 10, 2000, 1000000);
	CHECK(!motion_admit_mask(0x0E), "three more next to a running one: 10 + 2 x 50 us + running 50 us refused");
	/* a held motor (staged profile update, move waiting) counts as moving */
	reset_all();
	for (int i = 0; i < 4; i++) motion_set_profile_us(i, 20, 2000, 1000000);   /* 130 each */
	motion_hold(3, true);
	for (int i = 0; i < 2; i++) { CHECK(motion_admit(i), "motor %d next to a held one", i); motion_request(i, 1000); }
	CHECK(!motion_admit(2), "4th counted with the held motor: load 520 refused");
	motion_hold(3, false);
	CHECK(motion_admit(2), "released: 3 motors, load 390 admitted");
}

static void test_retarget_and_stop(void)
{
	printf("retargeting and stop requests\n");
	reset_all();
	motion_set_profile(0, 800.0f, 40000.0f, 1.0e6f);
	motion_request(0, 3000);
	sim_run_ms(20);
	CHECK(motion_request(0, 2000) == 0, "extension leftover");
	int ms = run_until_idle(0, 5000);
	CHECK(ms > 0 && pos[0] == 5000 && sim[0].hw_position == 5000, "extended move ended at %d", pos[0]);

	/* opposite request shortens the move (net position semantics) */
	reset_all();
	motion_set_profile(0, 800.0f, 40000.0f, 1.0e6f);
	motion_request(0, 10000);
	sim_run_ms(20);
	int32_t left = motion_request(0, -3000);
	CHECK(left == 0, "shortening leftover %d", left);
	ms = run_until_idle(0, 5000);
	CHECK(ms > 0 && pos[0] == 7000 && sim[0].hw_position == 7000, "shortened move ended at %d", pos[0]);

	/* reverse beyond the stopping distance: leftover returned, re-issued after stop */
	reset_all();
	motion_set_profile(0, 800.0f, 40000.0f, 1.0e6f);
	motion_request(0, 10000);
	sim_run_ms(40);
	int32_t pending = motion_request(0, -20000);
	CHECK(pending < 0 && pending > -20000, "reverse leftover %d", pending);
	int32_t stop_pos = 0;
	for (int k = 0; k < 5000 && pending != 0; k++) {
		sim_run_ms(1);
		if (motion_is_idle(0)) { stop_pos = pos[0]; pending = motion_request(0, pending); }
	}
	ms = run_until_idle(0, 5000);
	CHECK(ms > 0 && pos[0] == -10000 && sim[0].hw_position == -10000, "reverse ended at %d (stopped at %d)", pos[0], stop_pos);

	/* stop request: stops within one pulse period, position consistent */
	reset_all();
	motion_set_profile(0, 800.0f, 80000.0f, 2.0e6f);
	motion_request(0, 100000);
	sim_run_ms(30);
	uint32_t before = sim[0].pulses;
	motion_request_stop(0);
	CHECK(!motion_is_running(0), "running flag cleared immediately");
	sim_advance(0.0001);                                          /* 100 us: well past one 12.5 us period */
	CHECK(!sim[0].running, "timer still running 100 us after stop request");
	CHECK(sim[0].pulses - before <= 1, "%u pulses after stop request", sim[0].pulses - before);
	motion_tick_1ms();
	CHECK(pos[0] == sim[0].hw_position, "position %d vs hardware %d after stop", pos[0], sim[0].hw_position);
	CHECK(motion_take_stopped_mask() == 1, "stopped mask after stop request");
	motion_request_stop(0);                                       /* stop when idle: harmless */
	sim_run_ms(2);
	CHECK(motion_take_stopped_mask() == 0, "spurious stopped event");
}

static void test_legacy_accel(void)
{
	printf("legacy acceleration conversion\n");
	uint32_t a = motion_legacy_accel(250, 2000, 10);
	/* old default ramp: 175 pulses, T = 175*(2000+250)/2 us = 196.9 ms, dv = 3500 pulses/s */
	CHECK(a > 17000 && a < 18500, "legacy accel %u", a);
	reset_all();
	motion_set_profile_us(0, 250, 2000, a);
	rec_n = 0; sim_on_pulse = recorder;
	motion_request(0, 4000);
	run_until_idle(0, 5000);
	sim_on_pulse = 0;
	/* time to reach vmax should be close to the old ramp's 197 ms */
	int k = 0; while (k < rec_n && rec_per[k] > period_of(4000.0f)) k++;
	double t_ramp = rec_t[k] - rec_t[0];
	CHECK(fabs(t_ramp - 0.197) < 0.02, "ramp to vmax took %.1f ms", t_ramp * 1e3);
	/* the one-divide form matches the original four-divide conversion */
	int worst = 0;
	for (uint16_t nom = 10; nom <= 16000; nom = (uint16_t)(nom * 1.37f + 1))
		for (uint16_t st = nom + 1; st <= 16000; st = (uint16_t)(st * 1.61f + 1))
			for (uint16_t dp = 2; dp <= 2000; dp = (uint16_t)(dp * 2.3f)) {
				double n = (double)(st - nom) / dp; if (n < 1) n = 1;
				double T = n * (st + nom) * 0.5e-6;
				double r = (1e6 / nom - 1e6 / st) / T;
				r = r < 1 ? 1 : (r > 4e9 ? 4e9 : r);
				double got = motion_legacy_accel(nom, st, dp);
				if (fabs(got - r) > 1 + 2e-6 * r) worst++;
			}
	CHECK(worst == 0, "legacy accel off the reference in %d cases", worst);
	CHECK(motion_legacy_accel(250, 250, 10) == 1, "degenerate ramp");
	CHECK(motion_legacy_accel(250, 2000, 0) == 1, "zero step");
}

static void test_set_position(void)
{
	printf("set position while moving\n");
	reset_all();
	motion_set_profile(0, 800.0f, 20000.0f, 2.0e5f);
	motion_request(0, 5000);
	sim_run_ms(30);
	motion_set_position(0, 100000);
	int32_t hw_at_set = sim[0].hw_position;
	run_until_idle(0, 5000);
	CHECK(pos[0] == 100000 + (5000 - hw_at_set), "position after rebase %d", pos[0]);
}

static void test_jog(void)
{
	printf("jog (ImmediateSteps) mode\n");
	reset_all();
	motion_set_profile(0, 800.0f, 80000.0f, 2.0e6f);
	CHECK(motion_jog(0, 10000.0f, true), "jog admitted");
	sim_run_ms(51);                                           /* launch on the first tick, then 50 ms */
	CHECK(sim[0].running, "jog running");
	CHECK(sim[0].hw_position >= 490 && sim[0].hw_position <= 510, "jog travelled %d pulses in 50 ms", sim[0].hw_position);
	CHECK(sim[0].min_per == period_of(10000.0f) && sim[0].max_per == period_of(10000.0f), "jog speed not constant (%u..%u)", sim[0].min_per, sim[0].max_per);
	CHECK(!motion_admit(0), "positioning moves refused while jogging");
	CHECK(motion_request(0, 100) == 100, "relative request deferred while jogging");
	/* speed change in the same direction: no stop */
	uint32_t pulses_before = sim[0].pulses;
	CHECK(motion_jog(0, 20000.0f, true), "jog speed change admitted");
	sim_run_ms(20);
	CHECK(sim[0].running && sim[0].pulses > pulses_before, "jog continued through speed change");
	CHECK(sim[0].per == period_of(20000.0f), "jog period after speed change %u", sim[0].per);
	CHECK(pos[0] == sim[0].hw_position, "jog position %d vs hw %d", pos[0], sim[0].hw_position);
	/* reverse: stop first, then run the other way */
	int32_t p_rev = pos[0];
	CHECK(motion_jog(0, 10000.0f, false), "reverse jog admitted");
	sim_run_ms(30);
	CHECK(sim[0].running && !sim[0].dir_positive, "reverse jog running");
	CHECK(pos[0] < p_rev && pos[0] == sim[0].hw_position, "reverse jog position %d", pos[0]);
	/* stop */
	motion_jog_stop(0);
	sim_run_ms(2);
	CHECK(!sim[0].running && motion_is_idle(0), "jog stopped");
	CHECK(pos[0] == sim[0].hw_position, "position after jog stop %d vs %d", pos[0], sim[0].hw_position);
	CHECK(motion_take_stopped_mask() & 1, "stopped mask after jog");
	/* jog into a travel limit stops at the limit */
	reset_all();
	motion_set_limits(0, 0, 300);
	motion_jog(0, 10000.0f, true);
	sim_run_ms(100);
	CHECK(!sim[0].running && pos[0] == 300 && sim[0].hw_position == 300, "jog hit limit at %d", pos[0]);
	/* admission: a jog that would overload the slot next to two fast motors is refused */
	reset_all();
	for (int i = 1; i < 3; i++) { motion_set_profile_us(i, 12, 2000, 2000000); motion_request(i, 100000); }   /* 2 x 217 */
	CHECK(!motion_jog(0, 20000.0f, true), "3rd motor jog of cost 52 refused (load 486 > 473)");
	CHECK(motion_jog(0, 10000.0f, true), "3rd motor jog of cost 26 admitted (load 460)");
	/* a jog counts as a moving motor for the planner slot budget */
	reset_all();
	for (int i = 1; i < 4; i++) { motion_set_profile_us(i, 25, 2000, 1000000); motion_request(i, 100000); }   /* 3 x 104 */
	CHECK(!motion_jog(0, 30000.0f, true), "4th motor jog of cost 78 refused (load 390 > 368)");
	CHECK(motion_jog(0, 20000.0f, true), "4th motor jog of cost 52 admitted (load 364)");
}

/* ------------------------------------------------------------------------ */
/* Homing                                                                    */
/* ------------------------------------------------------------------------ */
static homing_params_t home_params(uint8_t input)
{
	/* 100 us fast (12.5 mm/s at 1.25 um), 500 us slow, 30 mm search, 1 mm backoff */
	homing_params_t p = { .config = input, .fast_us = 100, .slow_us = 500, .search = 26000, .backoff = 800 };
	return p;
}

/* Put motor i at hardware position hw (and position register hw). */
static void place(uint8_t i, int32_t hw) { sim[i].hw_position = hw; pos[i] = hw; }

static int run_until_homing_done(uint8_t mask, int max_ms)
{
	for (int ms = 0; ms < max_ms; ms++) {
		sim_run_ms(1);
		if (!(homing_active_mask() & mask)) return ms + 1;
	}
	return -1;
}

static void test_homing_basic(void)
{
	printf("homing: basic, repeatability, profile restored\n");
	reset_all();
	sim_set_profile(0, 500.0f, 4000.0f, 1.0e5f);
	place(0, 5000);
	sim_set_endstop(0, 0, 0, true, false);         /* active-high sensor, active at hw <= 0 */
	homing_params_t p = home_params(0);
	homing_take_changed();
	rec_n = 0;
	sim_on_pulse = recorder;
	homing_start(0, &p);
	CHECK(homing_take_changed() && homing_state() == 0x10, "state after start 0x%02x", homing_state());
	int ms = run_until_homing_done(1, 20000);
	sim_on_pulse = 0;
	CHECK(ms > 0, "homing did not finish");
	CHECK(homing_homed_mask() == 1 && homing_state() == 0x01, "homed state 0x%02x", homing_state());
	CHECK(homing_take_changed(), "change flag after homing");
	sim_run_ms(5);
	CHECK(pos[0] == 0, "position after homing %d", pos[0]);
	CHECK(sim[0].hw_position == -1, "stopped at hw %d (edge 0, one pulse past)", sim[0].hw_position);
	CHECK(motion_is_idle(0) && !sim[0].running, "motor idle after homing");
	CHECK(motion[0].vmax == 4000.0f && motion[0].v0 == 500.0f, "profile not restored (v0 %.0f vmax %.0f)", motion[0].v0, motion[0].vmax);
	/* 5001 search (to hw -1) + 800 backoff + 800 slow pulses; the last leg ran at 500 us, the search at 100 us */
	CHECK(rec_n == 5001 + 800 + 800, "homing emitted %d pulses", rec_n);
	uint16_t slow_min = 0xFFFF, fast_min = 0xFFFF;
	for (int k = rec_n - 800; k < rec_n; k++) if (rec_per[k] < slow_min) slow_min = rec_per[k];
	for (int k = 0; k < 5001; k++) if (rec_per[k] < fast_min) fast_min = rec_per[k];
	CHECK(slow_min == 2000, "slow leg min period %u ticks (500 us = 2000)", slow_min);
	CHECK(fast_min == 400, "search min period %u ticks (100 us = 400)", fast_min);
	/* home again from another place: same hardware point */
	motion_request(0, 3000);
	run_until_idle(0, 5000);
	homing_start(0, &p);
	CHECK(homing_homed_mask() == 0, "homed bit cleared at start");
	run_until_homing_done(1, 20000);
	sim_run_ms(5);
	CHECK(homing_homed_mask() == 1 && pos[0] == 0 && sim[0].hw_position == -1, "second home: pos %d hw %d", pos[0], sim[0].hw_position);
	CHECK((motion_take_stopped_mask() & 1) != 0, "motion reported stops");
}

static void test_homing_starts_on_sensor(void)
{
	printf("homing: starting inside the sensor\n");
	reset_all();
	place(0, -300);
	sim_set_endstop(0, 0, 0, true, false);
	sim_endstop[0].hysteresis = 20;
	CHECK(sim_endstop[0].active, "sensor active at start");
	homing_params_t p = home_params(0);
	homing_start(0, &p);
	run_until_homing_done(1, 20000);
	sim_run_ms(5);
	CHECK(homing_homed_mask() == 1 && pos[0] == 0 && sim[0].hw_position == -1, "pos %d hw %d", pos[0], sim[0].hw_position);
}

static void test_homing_failures(void)
{
	printf("homing: failures\n");
	/* sensor beyond the search distance */
	reset_all();
	place(0, 5000);
	sim_set_endstop(0, 0, -30000, true, false);
	homing_params_t p = home_params(0);
	homing_start(0, &p);
	run_until_homing_done(1, 30000);
	sim_run_ms(5);
	CHECK(homing_state() == 0, "not found: state 0x%02x", homing_state());
	CHECK(sim[0].pulses == 26000, "not found: travelled %u pulses", sim[0].pulses);
	/* wrong polarity: configured active-low, sensor is active-high and not triggered */
	reset_all();
	place(0, 5000);
	sim_set_endstop(0, 0, 0, true, false);
	p = home_params(0);
	p.config |= HOMING_CFG_ACTIVE_LOW;
	homing_start(0, &p);
	run_until_homing_done(1, 30000);
	sim_run_ms(5);
	CHECK(homing_state() == 0, "wrong polarity: state 0x%02x", homing_state());
	CHECK(sim[0].pulses == HOMING_CLEAR_BACKOFFS * 800 && sim[0].hw_position > 5000, "wrong polarity: travelled %u pulses to %d", sim[0].pulses, sim[0].hw_position);
	/* backoff shorter than the sensor's hysteresis */
	reset_all();
	place(0, 5000);
	sim_set_endstop(0, 0, 0, true, false);
	sim_endstop[0].hysteresis = 100;
	p = home_params(0);
	p.backoff = 50;
	homing_start(0, &p);
	run_until_homing_done(1, 30000);
	CHECK(homing_state() == 0, "short backoff: state 0x%02x", homing_state());
	/* cancel in the middle of the search */
	reset_all();
	sim_set_profile(0, 500.0f, 4000.0f, 1.0e5f);
	place(0, 5000);
	sim_set_endstop(0, 0, 0, true, false);
	p = home_params(0);
	homing_start(0, &p);
	sim_run_ms(100);
	CHECK(sim[0].running, "searching");
	homing_cancel(1);
	sim_run_ms(3);
	CHECK(homing_state() == 0 && !sim[0].running && motion_is_idle(0), "cancel: state 0x%02x", homing_state());
	CHECK(pos[0] == sim[0].hw_position, "cancel: position %d hw %d", pos[0], sim[0].hw_position);
	CHECK(motion[0].vmax == 4000.0f, "cancel: profile not restored");
	homing_cancel(1);                                  /* no effect when idle */
	CHECK(homing_state() == 0, "cancel when idle");
	/* lost: driver disabled after homing */
	homing_start(0, &p);
	run_until_homing_done(1, 20000);
	CHECK(homing_homed_mask() == 1, "homed before lost");
	homing_take_changed();
	homing_lost(1);
	CHECK(homing_homed_mask() == 0 && homing_take_changed(), "lost clears homed");
}

static void test_homing_limits_and_direction(void)
{
	printf("homing: travel limits ignored, positive direction\n");
	reset_all();
	place(0, 5000);
	motion_set_limits(0, 1000, 20000);                 /* stale limits would stop the search */
	sim_set_endstop(0, 0, 0, true, false);
	homing_params_t p = home_params(0);
	homing_start(0, &p);
	run_until_homing_done(1, 20000);
	sim_run_ms(5);
	CHECK(homing_homed_mask() == 1 && sim[0].hw_position == -1, "homed through a stale limit: hw %d", sim[0].hw_position);
	/* limits are active again afterwards: at 0 with MinPosition 1000, a negative move cannot start */
	motion_take_stopped_mask();
	motion_request(0, -10);
	sim_run_ms(5);
	CHECK(sim[0].hw_position == -1, "limits restored after homing");
	/* endstop at the positive end, active-low, on input 3 driving motor 1 */
	reset_all();
	place(1, -2000);
	sim_set_endstop(3, 1, 7000, false, true);
	p = home_params(3);
	p.config |= HOMING_CFG_POSITIVE | HOMING_CFG_ACTIVE_LOW;
	homing_start(1, &p);
	CHECK(homing_input_mask() == 0x08, "input mask 0x%02x", homing_input_mask());
	run_until_homing_done(2, 20000);
	sim_run_ms(5);
	CHECK(homing_homed_mask() == 2 && pos[1] == 0 && sim[1].hw_position == 7001, "positive: pos %d hw %d", pos[1], sim[1].hw_position);
}

static void test_homing_concurrent(void)
{
	printf("homing: several axes, late start, busy motor\n");
	reset_all();
	for (uint8_t i = 0; i < 4; i++) { place(i, 4000 + 1000 * i); sim_set_endstop(i, i, 0, true, false); }
	homing_params_t p[4];
	for (uint8_t i = 0; i < 4; i++) p[i] = home_params(i);
	CHECK(homing_admit(0x05, p), "two axes at 100 us admitted");
	homing_start(0, &p[0]);
	homing_start(2, &p[2]);
	sim_run_ms(50);
	CHECK(homing_state() == 0x50, "0 and 2 homing: 0x%02x", homing_state());
	/* motor 1 requested while 0 and 2 are searching */
	CHECK(homing_admit(0x02, p), "third axis admitted while two are homing");
	homing_start(1, &p[1]);
	CHECK(homing_state() == 0x70, "0, 1, 2 homing: 0x%02x", homing_state());
	/* a repeated request for an axis already homing is ignored (no restart) */
	int32_t hw0 = sim[0].hw_position;
	homing_start(0, &p[0]);
	sim_run_ms(10);
	CHECK(sim[0].hw_position < hw0, "axis 0 kept searching");
	/* motor 3 is busy with a move: homing stops it first */
	motion_request(3, 20000);
	sim_run_ms(20);
	CHECK(sim[3].running && sim[3].dir_positive, "motor 3 moving away");
	homing_start(3, &p[3]);
	int ms = run_until_homing_done(0x0F, 40000);
	sim_run_ms(5);
	CHECK(ms > 0 && homing_state() == 0x0F, "all homed: 0x%02x", homing_state());
	for (uint8_t i = 0; i < 4; i++)
		CHECK(pos[i] == 0 && sim[i].hw_position == -1, "axis %u: pos %d hw %d", i, pos[i], sim[i].hw_position);
	/* admission while homing (slot budget includes one profile change):
	 * four axes at 66 us fit (load 156 <= 157), at 65 us they do not (160) */
	for (uint8_t i = 0; i < 4; i++) p[i].fast_us = 66;
	CHECK(homing_admit(0x0F, p), "four axes at 66 us admitted");
	for (uint8_t i = 0; i < 4; i++) p[i].fast_us = 65;
	CHECK(!homing_admit(0x0F, p), "four axes at 65 us refused");
	CHECK(homing_admit(0x07, p), "three axes at 65 us admitted");
	/* two axes: 15 us fits (load 346 <= 368), 14 us does not (372); one at 10 us does */
	for (uint8_t i = 0; i < 4; i++) p[i].fast_us = 14;
	CHECK(!homing_admit(0x03, p), "two axes at 14 us refused");
	for (uint8_t i = 0; i < 4; i++) p[i].fast_us = 15;
	CHECK(homing_admit(0x03, p), "two axes at 15 us admitted");
	p[0].fast_us = 10;
	CHECK(homing_admit(0x01, p), "one axis at 10 us admitted");
	/* ...and axes between two legs keep their share */
	p[0].fast_us = 15;
	homing_start(0, &p[0]);
	homing_start(1, &p[1]);
	CHECK(!homing_admit(0x04, p), "budget reserved for axes between legs");
	/* a move next to a homing axis pays for the homing slot term too */
	reset_all();
	place(0, 4000); sim_set_endstop(0, 0, 0, true, false);
	p[0] = home_params(0);
	homing_start(0, &p[0]);
	sim_run_ms(5);                                    /* searching, limits suspended */
	for (int i = 1; i < 3; i++) motion_set_profile_us(i, 100, 2000, 1000000);
	motion_set_profile_us(3, 50, 2000, 1000000);
	CHECK(motion_admit(1) && motion_admit(2), "moves next to a homing axis");
	motion_request(1, 1000); motion_request(2, 1000);
	CHECK(motion_admit(3), "4th axis at 50 us next to three at 100 us, one homing (load 130)");
	motion_set_profile_us(3, 20, 2000, 1000000);   /* load 78 + 130 = 208: fits 4 motors (368), not while homing (157) */
	CHECK(!motion_admit(3), "4th axis at 20 us refused while homing");
}

/* ------------------------------------------------------------------------ */
/* Fast period / sqrt helpers and the incremental stop distance             */
/* ------------------------------------------------------------------------ */
#include <motion_port.h>
#include "motion_tables.h"

static void test_fast_helpers(void)
{
	printf("fast period and sqrt helpers\n");
	/* the tables match gen_motion_tables.py's formulas */
	int bad = 0;
	for (int i = 0; i <= 256; i++) {
		double m = 1.0 + i / 256.0;
		long sq_odd = lround(32768.0 * sqrt(2.0 * m)); if (sq_odd > 65535) sq_odd = 65535;
		if (motion_recip_tab[i] != lround(65536.0 / m) - 1) bad++;
		if (motion_sqrt_tab[0][i] != lround(32768.0 * sqrt(m))) bad++;
		if (motion_sqrt_tab[1][i] != sq_odd) bad++;
	}
	CHECK(bad == 0, "%d table entries differ from their formula", bad);

	/* period: within one tick of the exact rounded value up to 16000 ticks (two
	 * above); before rounding, within half a tick plus 3e-5 relative of the
	 * exact quotient; monotonic */
	int off = 0, nonmono = 0; double worst = 0; uint16_t prev = 0xFFFF;
	for (double v = 0.5; v < 2.0e5; v *= 1.00001) {
		uint16_t f = motion_period_fast((float)v);
		double exact = 4.0e6 / (double)(float)v;
		double ex_r = floor(exact + 0.5);
		if (ex_r < MOTION_MIN_PERIOD_TICKS) ex_r = MOTION_MIN_PERIOD_TICKS;
		if (ex_r > MOTION_MAX_PERIOD_TICKS) ex_r = MOTION_MAX_PERIOD_TICKS;
		if (fabs(f - ex_r) > (ex_r <= 16000 ? 1.0 : 2.0)) off++;
		if (exact > MOTION_MIN_PERIOD_TICKS && exact < MOTION_MAX_PERIOD_TICKS) {
			double rel = (fabs(f - exact) - 0.5) / exact;   /* error beyond the rounding */
			if (rel > worst) worst = rel;
		}
		if (f > prev) nonmono++;
		prev = f;
	}
	CHECK(off == 0, "%d speeds more than one tick off", off);
	CHECK(worst < 3e-5, "period relative error beyond rounding %.2e", worst);
	CHECK(nonmono == 0, "%d non-monotonic periods", nonmono);

	/* sqrt: relative error < 2e-5 from 1e-6 to 1e15 */
	worst = 0;
	for (double x = 1e-6; x < 1e15; x *= 1.0001) {
		double rel = fabs(motion_sqrt_fast((float)x) - sqrt((double)(float)x)) / sqrt((double)(float)x);
		if (rel > worst) worst = rel;
	}
	CHECK(worst < 2e-5, "sqrt relative error %.2e", worst);
	CHECK(motion_sqrt_fast(0.0f) == 0.0f && motion_sqrt_fast(-4.0f) == 0.0f, "sqrt of 0 / negative");

	/* reciprocal: relative error < 3e-5 from 1e-6 to 1e15 */
	worst = 0;
	for (double x = 1e-6; x < 1e15; x *= 1.0001) {
		double xf = (double)(float)x;
		double rel = fabs(motion_recip_fast((float)x) * xf - 1.0);
		if (rel > worst) worst = rel;
	}
	CHECK(worst < 3e-5, "reciprocal relative error %.2e", worst);
	CHECK(motion_recip_fast(1.0f) == 1.0f && motion_recip_fast(4.0f) == 0.25f, "reciprocal of powers of two");

	/* A long ramp (5000 accelerating ticks): the stop distance, kept up to date by
	 * additions, must still trigger the deceleration where the exact formula
	 * would. Triangle move: peak speed and duration match the ideal triangle. */
	reset_all();
	float v0 = 500.0f, a = 20000.0f;
	motion_set_profile(0, v0, 100000.0f, a);
	motion_request(0, 400000);
	int ms = run_until_idle(0, 30000);
	double vp = sqrt((double)v0 * v0 + (double)a * 400000.0);     /* d/2 = (vp^2 - v0^2) / 2a */
	double t_ideal = 2.0 * (vp - v0) / a;
	CHECK(ms > 0 && sim[0].hw_position == 400000, "long triangle landed at %d", sim[0].hw_position);
	CHECK(abs((int)sim[0].min_per - (int)lround(4.0e6 / vp)) <= 1, "peak period %u vs ideal %.2f", sim[0].min_per, 4.0e6 / vp);
	CHECK(fabs(ms * 1e-3 - t_ideal) < 0.02, "long triangle took %d ms vs ideal %.0f ms", ms, t_ideal * 1e3);
}

/* ------------------------------------------------------------------------ */
/* Staged profile updates                                                    */
/* ------------------------------------------------------------------------ */
static int profile_diff(uint8_t x, uint8_t y)
{
	const motion_t *a = &motion[x], *b = &motion[y];
	int d = 0;
#define FEQ(f) do { if (memcmp(&a->f, &b->f, sizeof a->f) != 0) { d++; printf("    field " #f " differs\n"); } } while (0)
	FEQ(a); FEQ(adt); FEQ(inv_2a); FEQ(k1); FEQ(v0); FEQ(dec_k); FEQ(sd0); FEQ(step0); FEQ(per_v0);
	FEQ(vmax); FEQ(per_vmax); FEQ(cruise_trigger); FEQ(cost_permille);
#undef FEQ
	return d;
}

static int stage_run(void)   /* returns the number of steps */
{
	int n = 0;
	while (motion_stage_busy()) { motion_stage_step(); n++; if (n > 10) break; }
	return n;
}

static void test_staged_profile(void)
{
	printf("staged profile updates\n");
	/* staged == synchronous, bit for bit: microsecond API */
	static const struct { uint16_t nom, start; uint32_t acc; } chg[] = {
		{ 100, 2000, 500000 },   /* initial */
		{ 50, 2000, 500000 },    /* cruise speed only */
		{ 50, 1000, 500000 },    /* start speed */
		{ 50, 1000, 200000 },    /* acceleration */
		{ 20, 300, 3000000 },    /* everything */
		{ 20, 300, 3000000 },    /* nothing */
	};
	reset_all();
	for (unsigned k = 0; k < sizeof chg / sizeof chg[0]; k++) {
		motion_set_profile_us(0, chg[k].nom, chg[k].start, chg[k].acc);
		CHECK(motion_stage_begin_us(1, chg[k].nom, chg[k].start, chg[k].acc), "stage begin %u", k);
		int steps = stage_run();
		CHECK(profile_diff(0, 1) == 0, "us change %u: staged differs from synchronous (%d steps)", k, steps);
		if (k == sizeof chg / sizeof chg[0] - 1) CHECK(steps == 0, "no change must not stage (%d steps)", steps);
		else if (k > 0) CHECK(steps == 4, "change %u took %d steps", k, steps);
	}
	/* float API */
	motion_set_profile(0, 700.0f, 45000.0f, 1.5e6f);
	motion_stage_begin(1, 700.0f, 45000.0f, 1.5e6f);
	stage_run();
	CHECK(profile_diff(0, 1) == 0, "float change: staged differs from synchronous");
	/* one motor at a time */
	CHECK(motion_stage_begin_us(2, 30, 2000, 400000), "first stage");
	CHECK(!motion_stage_begin_us(3, 30, 2000, 400000), "second stage refused while the first runs");
	motion_stage_step();
	CHECK(motion[2].per_vmax != 120, "profile changes only at commit");
	stage_run();
	CHECK(motion[2].per_vmax == 120 && motion_stage_begin_us(3, 30, 2000, 400000), "commit, then the next");
	stage_run();
	/* the new cost counts for admission at once, the larger of old and new until committed */
	reset_all();
	motion_set_profile_us(0, 100, 2000, 500000);              /* cost 26 */
	motion_stage_begin_us(0, 20, 2000, 500000);               /* cost 130 */
	CHECK(motion[0].cost_permille == 130, "staged cost %u", motion[0].cost_permille);
	stage_run();
	motion_stage_begin_us(0, 100, 2000, 500000);
	CHECK(motion[0].cost_permille == 130, "slower: old cost kept until commit (%u)", motion[0].cost_permille);
	stage_run();
	CHECK(motion[0].cost_permille == 26, "committed cost %u", motion[0].cost_permille);

	/* hold: no launch, not idle; released: launches */
	reset_all();
	motion_hold(2, true);
	CHECK(motion_request(2, 500) == 500, "held motor returns the request");
	sim_run_ms(5);
	CHECK(!sim[2].running && sim[2].pulses == 0 && !motion_is_idle(2), "held motor stays put and is not idle");
	CHECK(motion_jog(2, 5000.0f, true), "jog accepted while held");
	sim_run_ms(5);
	CHECK(!sim[2].running, "held motor does not start the jog");
	motion_jog_stop(2);
	motion_hold(2, false);
	CHECK(motion_is_idle(2) && motion_request(2, 500) == 0, "released motor launches");
	run_until_idle(2, 2000);
	CHECK(sim[2].hw_position == 500, "released move landed at %d", sim[2].hw_position);

	/* a staged change on a moving motor applies at commit; the count stays exact */
	reset_all();
	motion_set_profile_us(0, 50, 2000, 200000);
	motion_request(0, 20000);
	sim_run_ms(150);                                           /* cruising at 50 us */
	CHECK(sim[0].min_per == 200, "cruising at 50 us (min period %u)", sim[0].min_per);
	motion_stage_begin_us(0, 25, 2000, 200000);               /* faster */
	for (int k = 0; k < 4; k++) { sim_run_ms(1); motion_stage_step(); }
	sim_run_ms(200);
	CHECK(sim[0].min_per == 100, "re-accelerated to 25 us after the commit (min period %u)", sim[0].min_per);
	int ms = run_until_idle(0, 5000);
	CHECK(ms > 0 && sim[0].hw_position == 20000 && pos[0] == 20000, "move with a staged change landed at %d", sim[0].hw_position);
}

int main(void)
{
	test_fast_helpers();
	test_staged_profile();
	test_jog();
	test_exact_counts();
	test_trapezoid_shape();
	test_limits();
	test_admission();
	test_retarget_and_stop();
	test_legacy_accel();
	test_set_position();
	test_homing_basic();
	test_homing_starts_on_sensor();
	test_homing_failures();
	test_homing_limits_and_direction();
	test_homing_concurrent();
	printf("%d checks, %d failures\n", checks, failures);
	return failures ? 1 : 0;
}
