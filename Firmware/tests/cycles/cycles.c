/*
 * cycles.c - CPU cycles of the motion planner, measured in simavr.
 *
 * Runs the unmodified ../../StepperDriver/motion.c on a simulated ATmega128
 * (see motion_port.h here) and times motion_tick_1ms() with Timer1 at the CPU
 * clock while N identical motors make the same trapezoidal move. Pulses are
 * emulated between ticks with the real MOTION_ISR_BODY. Prints, per scenario,
 * the cycles of starting the moves and of the planner tick in each phase of the
 * move (max and mean), and the same in microseconds at the board's 32 MHz.
 *
 *   ./run.sh            (builds with avr-gcc, runs with simavr)
 */
#include "motion.h"
#include <motion_port.h>
#include <avr/sleep.h>

/* ---- HAL ---------------------------------------------------------------- */
static uint8_t hw_running[MOTION_MOTORS];
void motion_hal_start(uint8_t i, uint16_t period_ticks, bool dir_positive) { hw_running[i] = 1; }
void motion_hal_set_period(uint8_t i, uint16_t period_ticks) {}
bool motion_hal_timer_running(uint8_t i) { return hw_running[i]; }
void motion_hal_led(uint8_t i, bool on) {}

/* ---- output -------------------------------------------------------------- */
static void putc0(char c) { while (!(UCSR0A & (1 << UDRE0))); UDR0 = c; }
static void puts0(const char *s) { while (*s) putc0(*s++); }
static void putu(uint32_t v, uint8_t width)
{
	char b[11]; uint8_t n = 0;
	do { b[n++] = (char)('0' + v % 10); v /= 10; } while (v);
	while (width > n) { putc0(' '); width--; }
	while (n) putc0(b[--n]);
}
/* cycles at 32 MHz, as "us" with one decimal */
static void put_us(uint32_t cyc) { uint32_t t = (cyc * 10 + 16) / 32; putu(t / 10, 4); putc0('.'); putu(t % 10, 1); }

/* ---- timing -------------------------------------------------------------- */
static uint16_t overhead;
static inline uint16_t now(void) { return TCNT1; }

static int32_t pos[MOTION_MOTORS];
static uint16_t acc[MOTION_MOTORS];

static void emulate_pulses_1ms(void)
{
	for (uint8_t i = 0; i < MOTION_MOTORS; i++) {
		acc[i] += 4000;   /* timer ticks per ms */
		while (hw_running[i] && acc[i] >= motion[i].period_ticks) {
			acc[i] -= motion[i].period_ticks;
			MOTION_ISR_BODY(motion[i], hw_running[i] = 0);
		}
		if (!hw_running[i]) acc[i] = 0;
	}
}

enum { PH_ACCEL, PH_CRUISE, PH_DECEL, PH_N };
static const char *const ph_name[PH_N] = { "accel ", "cruise", "decel " };

static void scenario(uint8_t n, uint16_t interval_us, uint16_t start_us, uint32_t accel, int32_t pulses)
{
	uint32_t mx[PH_N] = {0}, sum[PH_N] = {0}; uint16_t cnt[PH_N] = {0};
	uint16_t start_max, idle_max = 0;
	for (uint8_t i = 0; i < MOTION_MOTORS; i++) { pos[i] = 0; acc[i] = 0; hw_running[i] = 0; }
	motion_init(pos);
	for (uint8_t i = 0; i < n; i++) motion_set_profile_us(i, interval_us, start_us, accel);

	uint16_t t0 = now();
	for (uint8_t i = 0; i < n; i++) motion_request(i, pulses);
	start_max = (uint16_t)(now() - t0 - overhead);

	for (uint16_t ms = 0; ms < 60000; ms++) {
		uint8_t ph = motion[0].cruising ? PH_CRUISE : motion[0].decel ? PH_DECEL : PH_ACCEL;
		uint8_t moving = motion[0].running;
		t0 = now();
		motion_tick_1ms();
		uint16_t c = (uint16_t)(now() - t0 - overhead);
		if (moving) {
			if (c > mx[ph]) mx[ph] = c;
			sum[ph] += c; cnt[ph]++;
		} else if (!hw_running[0] && !motion[0].stopped) {
			if (c > idle_max) idle_max = c;
			break;
		}
		emulate_pulses_1ms();
	}
	(void)motion_take_stopped_mask();

	putu(n, 1); puts0(" x "); putu(interval_us, 3); puts0(" us, a="); putu(accel, 7);
	puts0(", "); putu((uint32_t)pulses, 5); puts0(" pulses | start "); putu(start_max, 5); puts0(" cyc\n");
	for (uint8_t p = 0; p < PH_N; p++) {
		puts0("   tick "); puts0(ph_name[p]); puts0(": max "); putu(mx[p], 5); puts0(" cyc ="); put_us(mx[p]);
		puts0(" us, mean "); putu(cnt[p] ? sum[p] / cnt[p] : 0, 5); puts0(" cyc ="); put_us(cnt[p] ? sum[p] / cnt[p] : 0);
		puts0(" us  ("); putu(cnt[p], 1); puts0(" ticks)\n");
	}
	puts0("   tick idle  : "); putu(idle_max, 5); puts0(" cyc\n");
}

int main(void)
{
	UCSR0B = (1 << TXEN0);
	TCCR1B = (1 << CS10);   /* Timer1 at the CPU clock */
	uint16_t a = now(); uint16_t b = now(); overhead = (uint16_t)(b - a);
	puts0("motion_tick_1ms cycles (simavr ATmega128; us at 32 MHz)\n");
	{   /* homing changes profiles inside the planner slot, all motors in the same tick at its start */
		motion_init(pos);
		uint16_t t0 = now();
		motion_set_profile(0, 500.0f, 10000.0f, 400000.0f);
		uint16_t c = (uint16_t)(now() - t0 - overhead);
		puts0("motion_set_profile, all new:   "); putu(c, 5); puts0(" cyc ="); put_us(c); puts0(" us\n");
		t0 = now();
		motion_set_profile(0, 500.0f, 2000.0f, 400000.0f);   /* homing leg: only vmax changes */
		c = (uint16_t)(now() - t0 - overhead);
		puts0("motion_set_profile, vmax only: "); putu(c, 5); puts0(" cyc ="); put_us(c); puts0(" us\n");
		t0 = now();
		motion_set_profile_us(0, 100, 2000, 400000);
		c = (uint16_t)(now() - t0 - overhead);
		puts0("motion_set_profile_us:         "); putu(c, 5); puts0(" cyc ="); put_us(c); puts0(" us\n");
		{   /* StepAccelerationInterval conversion, one staged step of its own */
			volatile uint16_t nom = 250, st = 2000, dp = 10;
			t0 = now();
			volatile uint32_t la = motion_legacy_accel(nom, st, dp);
			c = (uint16_t)(now() - t0 - overhead);
			(void)la;
			puts0("motion_legacy_accel:           "); putu(c, 5); puts0(" cyc ="); put_us(c); puts0(" us\n");
		}
		float v0 = motion[0].v0, a = motion[0].a;
		t0 = now();
		motion_set_speed_us(0, v0, 500, a);                    /* homing leg: fast -> slow */
		c = (uint16_t)(now() - t0 - overhead);
		puts0("motion_set_speed_us (homing):  "); putu(c, 5); puts0(" cyc ="); put_us(c); puts0(" us\n");
		/* end of homing: the registers' profile comes back (same acceleration) */
		motion_set_profile_us(1, 100, 2000, 400000);
		motion_set_speed_us(1, motion[1].v0, 500, motion[1].a);   /* last leg: slow, v0 kept */
		t0 = now();
		motion_set_profile_us(1, 100, 2000, 400000);
		c = (uint16_t)(now() - t0 - overhead);
		puts0("restore, vmax back:            "); putu(c, 5); puts0(" cyc ="); put_us(c); puts0(" us\n");
		motion_set_profile_us(2, 100, 300, 400000);
		motion_set_speed_us(2, motion[2].v0, 500, motion[2].a);   /* slow leg below v0: v0 lowered */
		t0 = now();
		motion_set_profile_us(2, 100, 300, 400000);
		c = (uint16_t)(now() - t0 - overhead);
		puts0("restore, vmax and v0 back:     "); putu(c, 5); puts0(" cyc ="); put_us(c); puts0(" us\n");
		/* staged update of a moving motor, everything changed: begin + 4 steps */
		motion_init(pos);
		motion_set_profile_us(3, 100, 2000, 400000);
		motion_request(3, 100000);
		motion_tick_1ms();
		t0 = now();
		motion_stage_begin_us(3, 20, 300, 3000000);
		c = (uint16_t)(now() - t0 - overhead);
		puts0("staged: begin_us "); putu(c, 5);
		for (uint8_t k = 1; k <= 4; k++) {
			t0 = now();
			motion_stage_step();
			c = (uint16_t)(now() - t0 - overhead);
			puts0(", step "); putu(k, 1); puts0(" "); putu(c, 5);
		}
		puts0(" cyc\n");
		hw_running[3] = 0;
	}
	scenario(1, 100, 2000, 500000, 8000);
	scenario(4, 100, 2000, 500000, 8000);
	scenario(4, 50, 2000, 500000, 8000);
	scenario(4, 50, 2000, 500000, 800);
	scenario(2, 10, 2000, 2000000, 8000);
	puts0("done\n");
	cli();
	sleep_enable();
	sleep_cpu();
	for (;;) {}
}
