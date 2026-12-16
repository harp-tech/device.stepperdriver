/*
 * motion.h - trapezoidal motion engine for the Harp StepperDriver.
 *
 * Platform independent: this file and motion.c contain no AVR headers, so the
 * host-side unit tests (../tests) compile the exact code that runs on the board.
 * Hardware access goes through the small HAL declared in motion_port.h.
 *
 * Architecture:
 *   - The STEP pulse train is produced by a hardware timer in PWM mode.
 *   - One interrupt per pulse (MOTION_ISR_BODY) only decrements `remaining`
 *     and stops the timer when the move is complete or a stop was requested.
 *     It touches nothing else, so it costs ~2 us on a 32 MHz XMEGA.
 *   - motion_tick_1ms(), called from the Harp core's 1 ms callback, does all
 *     the arithmetic: accelerate, decide when to decelerate from the remaining
 *     distance, convert speed to a timer period, track position, enforce the
 *     travel limits and report completed moves.
 */
#ifndef MOTION_H
#define MOTION_H

#include <stdint.h>
/* The Harp core library predates <stdbool.h>; keep its convention so the
 * prototypes it exports see the same `bool` everywhere. */
#ifndef bool
	#define bool uint8_t
#endif
#ifndef true
	#define true 1
	#define false 0
#endif

#define MOTION_MOTORS           4

/* Timer: 32 MHz / 8 -> 4 MHz, 0.25 us per tick, 16-bit period. */
#define MOTION_F_TICK_HZ        4000000UL
#define MOTION_PULSE_TICKS      8          /* 2 us STEP pulse (TMC2210 needs >= ~0.1 us) */
#define MOTION_MIN_PERIOD_TICKS 40         /* 10 us between pulses (100k pulses/s) */
#define MOTION_MAX_PERIOD_TICKS 65535      /* 16.38 ms between pulses */
#define MOTION_DT_S             0.001f     /* planner tick */

/* Admission control. A move, jog or homing request is refused unless both hold:
 *  1. Planner slot. The Harp core runs its callbacks in a LOW-level timer
 *     interrupt; slot n runs the 1 ms callback (planner, homing) when n is even.
 *     The slot ends at the next timer compare, 480 or 512 us after it started
 *     (15 or 16 ticks of 32 us), and is fatal (core halts, power-cycle) if the
 *     callbacks are still running then. With n motors moving the slot needs
 *     about BASE + n * PER_MOTOR us of CPU, stretched by the step interrupts
 *     (MED level) to (BASE + n * PER_MOTOR) / (1 - load), where load is the sum
 *     over moving motors of MOTION_ISR_COST_NS / period. That must stay below
 *     MOTION_SLOT_MAX_US: with the ~10 us measured entry latency, at least 90 us
 *     (19%) before the 480 us deadline.
 *  2. Pulse latency. The step interrupt only counts pulses (the timer makes
 *     them): if it waits longer than one period an overflow is lost, and so is
 *     a pulse from the count. Its worst wait is the other motors' step
 *     interrupts plus MOTION_LATENCY_FIXED_NS (the HIGH-level USB receive
 *     interrupt, ~2.4 us a byte, and short interrupts-off sections); the
 *     fastest motor's period must be at least 1.25 times that.
 * BASE comes from bench measurements of the slot (tests/hw/10_planner_timing.py,
 * Microchip avr-gcc 5.4 -Os); PER_MOTOR is the cost of one ramping motor: the
 * planner measures ~1150 cycles a tick in simavr (tests/cycles), ~30 us on
 * the board, and 40 keeps a margin over that. Jogging and
 * homing motors count like ramping ones (a jog at speed costs less). While any
 * axis homes, the slot also pays for one profile change: homing starts or ends
 * at most one leg per tick, and the costliest, restoring the registers'
 * profile when v0 changes back too, takes ~3200 cycles in simavr (~80 us on the
 * board): MOTION_SLOT_HOMING_US more.
 * Result: one or two motors at 10 us, three at 17 us, four at 29 us; while
 * homing, one at 10 us, two at 15 us, three at 30 us, four at 66 us. On the
 * board, at each non-homing limit with AccumulatedSteps events at 100 Hz, the
 * tightest slot ends 140 us or more before its deadline; with profile writes
 * during the moves too, 84 us (two at 10 us), 107 us (three at 17 us) and
 * 127 us (four at 29 us). With an axis homing over and over and the others
 * at the fastest speed admitted next to it, 67 us or more. */
#define MOTION_ISR_COST_NS          2600
#define MOTION_SLOT_BASE_US         80
#define MOTION_SLOT_PER_MOTOR_US    40
#define MOTION_SLOT_MAX_US          380
#define MOTION_SLOT_HOMING_US       80
#define MOTION_LATENCY_FIXED_NS     3500

typedef struct {
	/* --- shared with the step interrupt --- */
	volatile uint32_t remaining;     /* pulses still to emit in this move */
	volatile uint8_t  stop_req;      /* 1: stop at the next pulse */
	volatile uint8_t  stopped;       /* set by the ISR when the timer has been stopped */
	/* --- planner state (LOW interrupt level only: the core's slot and the input
	 *     interrupts, which do not preempt each other; never the step interrupt) --- */
	uint8_t  running : 1;            /* a move is in progress (cleared as soon as a stop is requested) */
	uint8_t  dir_positive : 1;
	uint8_t  decel : 1;
	uint8_t  cruising : 1;           /* at constant speed (vmax, or the jog speed): no float maths per tick */
	uint8_t  jog : 1;                /* current move is a jog: no ramp, no end */
	uint8_t  jog_pending : 1;        /* a jog request waits to be applied by the tick */
	uint8_t  jog_dir_positive : 1;
	uint32_t total;                  /* pulses in this move */
	int32_t  start_pos;              /* position when the move started */
	uint32_t cruise_trigger;         /* while cruising: start decelerating once remaining <= this */
	float    v;                      /* current speed, pulses/s */
	float    v0;                     /* start/stop speed, pulses/s */
	float    vmax;                   /* cruise speed, pulses/s */
	float    a;                      /* acceleration, pulses/s^2 */
	/* --- derived from the profile by motion_set_profile(), so a planner tick has no
	 *     divides and no sqrtf (see motion_tick_1ms) --- */
	float    adt;                    /* a * MOTION_DT_S: speed gained per tick */
	float    inv_2a;                 /* 1 / (2a) */
	float    dec_k;                  /* adt^2 + v0^2, the constant under the deceleration sqrt */
	float    k1;                     /* a * dt^2: growth of sd_step per accelerating tick */
	float    sd0, step0;             /* sd and sd_step at v0 */
	uint16_t per_v0, per_vmax;       /* exact timer periods at v0 and vmax */
	/* --- while accelerating: stop distance at v, updated with two additions --- */
	float    sd;                     /* (v^2 - v0^2) / (2a) + v * dt */
	float    sd_step;                /* sd(v + adt) - sd(v) */
	uint16_t period_ticks;           /* last period handed to the timer */
	uint16_t cost_permille;          /* CPU cost of this motor at vmax, for admission control */
	/* --- jog (constant speed, ImmediateSteps registers; flags above) --- */
	float    jog_v;                  /* requested jog speed, pulses/s */
} motion_t;

extern motion_t motion[MOTION_MOTORS];

/* pos: array of 4 int32 position registers the engine keeps updated. */
void motion_init(int32_t *pos);

/* Travel limits in position units; 0 disables a limit (as the registers define). */
void motion_set_limits(uint8_t i, int32_t min_lim, int32_t max_lim);
/* Suspend (true) or restore the travel limits of axis i, e.g. while homing. */
void motion_ignore_limits(uint8_t i, bool ignore);

/* Profile in register units (microseconds between pulses) or directly in pulses/s. */
void motion_set_profile_us(uint8_t i, uint16_t nominal_us, uint16_t start_us, uint32_t accel_pulses_s2);
void motion_set_profile(uint8_t i, float v0, float vmax, float a);
/* Cruise speed from microseconds between pulses, start speed v0 (lowered to the
 * cruise speed if faster) and acceleration a: homing's legs. Cheap when only
 * the cruise speed changes. */
void motion_set_speed_us(uint8_t i, float v0, uint16_t nominal_us, float a);

/* Staged profile updates, for profile changes requested from the core's command
 * slot (register writes, Quick moves). A full update costs ~4000 cycles, too
 * much for one slot next to fast motors; staged, it is split into steps of at
 * most ~1300 cycles, run one per call of motion_stage_step(), and the motor's
 * live profile changes only at the last step (a single shadow copy holds the
 * work in progress, so one motor is staged at a time).
 * motion_stage_begin*() return false if another motor is being staged. The new
 * step interrupt cost counts for admission at once (the larger of the old and
 * the new until the update is committed). Hold the motor (motion_hold) from the
 * request until the update is done so no move starts on the old profile. */
bool motion_stage_begin(uint8_t i, float v0, float vmax, float a);
bool motion_stage_begin_us(uint8_t i, uint16_t nominal_us, uint16_t start_us, uint32_t accel);
/* Run one step; returns the motor whose update it completed, or 0xFF. */
uint8_t motion_stage_step(void);
bool motion_stage_busy(void);

/* A held motor starts no move or jog (motion_request returns the steps for a
 * later retry) and does not count as idle. Moves in progress are unaffected. */
void motion_hold(uint8_t i, bool hold);

/* Equivalent constant acceleration for the firmware <= 0.7 ramp that removed
 * `dp_us` from the pulse interval on every pulse (kept for backward compatibility). */
uint32_t motion_legacy_accel(uint16_t nominal_us, uint16_t start_us, uint16_t dp_us);

/* True if starting motor i at its configured speed fits the CPU budget next to
 * the motors already moving. Cheap integer arithmetic, safe from any context. */
bool motion_admit(uint8_t i);
/* Step interrupt load (permille of the CPU) of one motor pulsing at v pulses/s,
 * or with `us` microseconds between pulses (integer arithmetic). */
uint16_t motion_cost_permille(float v);
uint16_t motion_cost_us(uint16_t us);
/* True if motor i could move at step interrupt cost `cost` next to the motors
 * moving now (for a speed change, or a move whose profile is still staged). */
bool motion_admit_cost(uint8_t i, uint16_t cost);
/* motion_admit() for several motors starting together (array registers). */
bool motion_admit_mask(uint8_t mask);
/* Count motor i at least at `cost` for admission (a staged speed change). */
void motion_raise_cost(uint8_t i, uint16_t cost);
/* A set of moving motors, for admission control: start from the motors moving
 * now (leaving out those in exclude_mask), add the candidates, then check. */
typedef struct {
	uint16_t isr_permille;           /* total step interrupt load */
	uint16_t max_cost;               /* load of the fastest motor */
	uint8_t  moving;                 /* number of motors */
	uint8_t  homing;                 /* an axis is homing (or about to) */
} motion_load_t;
void motion_load_running(motion_load_t *l, uint8_t exclude_mask);
void motion_load_add(motion_load_t *l, uint16_t cost_permille);
bool motion_load_fits(const motion_load_t *l);

/* Fast helpers used by the planner tick (exported for the host tests):
 * timer period for v pulses/s, clamped like the exact conversion, relative
 * error < 3e-5 (within one tick of it up to 16000 ticks, two above); and
 * sqrtf(x) for x >= 0, relative error < 2e-5. Integer arithmetic on the
 * float's bits plus a 257-entry table each. */
uint16_t motion_period_fast(float v);
float    motion_sqrt_fast(float x);
float    motion_recip_fast(float x);   /* 1/x for x > 0, relative error < 3e-5 */

/* Relative move request, same contract as the old user_sent_request():
 * starts a move, or extends/shortens the current one. Returns the part of the
 * request that could not be applied now (opposite direction), to be re-issued
 * once the motor has stopped. Call from the 1 ms context. */
int32_t motion_request(uint8_t i, int32_t steps);

/* Continuous rotation at a constant speed (ImmediateSteps semantics: no ramp).
 * Speed changes take effect within 1 ms; a direction change stops the motor
 * first and restarts it. Returns false if refused by admission control.
 * Safe from any context; the launch itself happens in motion_tick_1ms(). */
bool motion_jog(uint8_t i, float v, bool positive);
void motion_jog_stop(uint8_t i);
bool motion_is_jogging(uint8_t i);

/* Ask the motor to stop at the next pulse. Safe from any interrupt context. */
void motion_request_stop(uint8_t i);
bool motion_is_running(uint8_t i);
bool motion_is_idle(uint8_t i);   /* not running and the timer has fully stopped */

/* Set the position register while keeping a running move consistent. */
void motion_set_position(uint8_t i, int32_t pos);

/* Planner. Call once per millisecond from a low-priority context. */
void motion_tick_1ms(void);

/* Bit mask of motors whose move ended (or was stopped) since the last call. */
uint8_t motion_take_stopped_mask(void);

/* Body of the per-pulse interrupt, shared between the AVR ISR macros and the
 * host simulator. `hw_stop` must stop the timer and the pulse output. */
#define MOTION_ISR_BODY(m, hw_stop)                                   \
	do {                                                              \
		uint32_t r_ = (m).remaining - 1;                              \
		(m).remaining = r_;                                           \
		if (r_ == 0 || (m).stop_req) {                                \
			hw_stop;                                                  \
			(m).stopped = 1;                                          \
		}                                                             \
	} while (0)

#endif /* MOTION_H */
