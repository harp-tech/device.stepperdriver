/*
 * stepper_control.c - AVR XMEGA glue for the motion engine.
 *
 * Pulse generation: TCx0 in single-slope PWM, prescaler DIV8 (0.25 us/tick),
 * CCA = 2 us pulse. One MED-level overflow interrupt per pulse runs
 * MOTION_ISR_BODY: a 32-bit decrement and a stop check, nothing else. All
 * speed arithmetic lives in motion_tick_1ms() (LOW level, 1 ms callback).
 *
 * 16-bit timer registers are written only from the planner, inside
 * MOTION_ATOMIC(), because the XMEGA shares one TEMP byte per timer between
 * all 16-bit accesses; the ISR touches only 8-bit registers.
 */
#include "stepper_control.h"
#include "homing.h"
#include "motion_port.h"
#include "app_ios_and_regs.h"
#include "hwbp_core.h"
#include "quick_movement.h"

extern AppRegs app_regs;

/************************************************************************/
/* Hardware map                                                         */
/************************************************************************/
static TC0_t * const motor_timer[MOTION_MOTORS] = { &TCC0, &TCD0, &TCE0, &TCF0 };
static PORT_t * const dir_port[MOTION_MOTORS]   = { &PORTC, &PORTD, &PORTE, &PORTF };
static const uint8_t dir_pin[MOTION_MOTORS]     = { 1, 1, 1, 1 };
static PORT_t * const led_port[MOTION_MOTORS]   = { &PORTH, &PORTH, &PORTJ, &PORTQ };
static const uint8_t led_pin[MOTION_MOTORS]     = { 3, 4, 0, 1 };

/************************************************************************/
/* motion_port.h implementation                                         */
/************************************************************************/
void motion_hal_start(uint8_t i, uint16_t period_ticks, bool dir_positive)
{
	TC0_t *t = motor_timer[i];

	if (dir_positive) dir_port[i]->OUTSET = (1 << dir_pin[i]);
	else              dir_port[i]->OUTCLR = (1 << dir_pin[i]);
	/* DIR-to-STEP setup time is 20 ns; the register writes below take far longer. */

	MOTION_ATOMIC() {
		t->CTRLA    = TC_CLKSEL_OFF_gc;
		t->CTRLFSET = TC_CMD_RESET_gc;            /* all timer registers to defaults */
		t->PER      = period_ticks;
		t->CCA      = MOTION_PULSE_TICKS;
		t->CTRLB    = TC_WGMODE_SS_gc | TC0_CCAEN_bm;
		t->INTCTRLB = 0;                           /* no compare interrupts */
		t->INTFLAGS = 0xFF;                        /* clear stale flags */
		t->INTCTRLA = TC_OVFINTLVL_MED_gc;
		t->CTRLA    = TC_CLKSEL_DIV8_gc;
	}
}

void motion_hal_set_period(uint8_t i, uint16_t period_ticks)
{
	MOTION_ATOMIC() { motor_timer[i]->PERBUF = period_ticks; }
}

bool motion_hal_timer_running(uint8_t i)
{
	return motor_timer[i]->CTRLA != 0;
}

void motion_hal_led(uint8_t i, bool on)
{
	if (on) {
		if (core_bool_is_visual_enabled()) led_port[i]->OUTSET = (1 << led_pin[i]);
	} else {
		led_port[i]->OUTCLR = (1 << led_pin[i]);
	}
}

/************************************************************************/
/* Per-pulse interrupts: fixed addresses, 8-bit registers only           */
/************************************************************************/
#define STOP_TIMER(T) ((T).CTRLB &= (uint8_t)~TC0_CCAEN_bm, (T).CTRLA = 0, (T).INTCTRLA = 0)

ISR(TCC0_OVF_vect) { MOTION_ISR_BODY(motion[0], STOP_TIMER(TCC0)); }
ISR(TCD0_OVF_vect) { MOTION_ISR_BODY(motion[1], STOP_TIMER(TCD0)); }
ISR(TCE0_OVF_vect) { MOTION_ISR_BODY(motion[2], STOP_TIMER(TCE0)); }
ISR(TCF0_OVF_vect) { MOTION_ISR_BODY(motion[3], STOP_TIMER(TCF0)); }

/************************************************************************/
/* Register <-> engine                                                  */
/************************************************************************/
static uint16_t reg_u16(const uint16_t *base, uint8_t i) { return base[i]; }

static void load_motor_profile(uint8_t i)
{
	uint16_t nominal = reg_u16(&app_regs.REG_MOTOR0_NOMINAL_STEP_INTERVAL, i);
	uint16_t start   = reg_u16(&app_regs.REG_MOTOR0_MAXIMUM_STEP_INTERVAL, i);
	uint32_t accel   = (&app_regs.REG_MOTOR0_ACCELERATION)[i];
	motion_set_profile_us(i, nominal, start, accel);
}

/* Profile changes requested by register writes and Quick moves run in the
 * core's command slot, where a full update (~100 us) next to fast motors and a
 * periodic event can overrun the slot: they are staged (motion.h), one step per
 * command slot without an event (profile_stage_tick), and the motor is held
 * (starts no move) until its update is committed, ~5 ms later. */
static uint8_t reg_pending;     /* registers changed, update not started */
static uint8_t quick_pending;   /* Quick move: profile from the Quick registers, not started */
static uint8_t quick_busy;      /* Quick profile requested or staging (Quick registers locked) */
static uint8_t legacy_pending;  /* StepAccelerationInterval written: Acceleration not converted yet */
static uint8_t stage_next;

static uint16_t effective_nominal_us(uint16_t nominal, uint16_t start) { return nominal > start ? start : nominal; }

void refresh_motor_profile(uint8_t i)
{
	if (i >= MOTION_MOTORS) return;
	if (homing_is_active(i)) return;   /* homing sets its own speeds and reloads these when done */
	uint16_t nominal = reg_u16(&app_regs.REG_MOTOR0_NOMINAL_STEP_INTERVAL, i);
	uint16_t start   = reg_u16(&app_regs.REG_MOTOR0_MAXIMUM_STEP_INTERVAL, i);
	motion_raise_cost(i, motion_cost_us(effective_nominal_us(nominal, start)));
	reg_pending |= (uint8_t)(1u << i);
	motion_hold(i, true);
}

bool profile_write_allowed(uint8_t i, uint16_t nominal_us, uint16_t start_us)
{
	if (i >= MOTION_MOTORS) return false;
	if (quick_busy & (1u << i)) return false;   /* a Quick move's profile is being applied */
	if (homing_is_active(i)) return true;       /* applied when homing ends */
	/* a moving motor changes speed at once: it must still fit next to the others */
	if (motion_is_running(i) && !motion_is_jogging(i) &&
	    !motion_admit_cost(i, motion_cost_us(effective_nominal_us(nominal_us, start_us))))
		return false;
	return true;
}

void quick_profile_request(uint8_t i, uint16_t cost)
{
	motion_raise_cost(i, cost);
	quick_pending |= (uint8_t)(1u << i);
	quick_busy |= (uint8_t)(1u << i);
	motion_hold(i, true);
}

bool quick_profile_busy(uint8_t i) { return (quick_busy & (1u << i)) != 0; }

void legacy_accel_request(uint8_t i)
{
	if (i >= MOTION_MOTORS) return;
	legacy_pending |= (uint8_t)(1u << i);
	refresh_motor_profile(i);   /* hold the motor; staged once Acceleration is converted */
}

void legacy_accel_cancel(uint8_t i)
{
	if (i < MOTION_MOTORS) legacy_pending &= (uint8_t)~(1u << i);
}

static void stage_done(uint8_t i)
{
	uint8_t bit = (uint8_t)(1u << i);
	if ((reg_pending | quick_pending | legacy_pending) & bit) return;   /* another update queued: keep holding */
	quick_busy &= (uint8_t)~bit;
	motion_hold(i, false);
}

void profile_stage_tick(void)
{
	/* StepAccelerationInterval (deprecated): convert to Acceleration in a step of
	 * its own (one float divide), then stage the profile like any other write. */
	if (legacy_pending) {
		for (uint8_t i = 0; i < MOTION_MOTORS; i++) {
			uint8_t bit = (uint8_t)(1u << i);
			if (!(legacy_pending & bit)) continue;
			legacy_pending &= (uint8_t)~bit;
			(&app_regs.REG_MOTOR0_ACCELERATION)[i] =
				motion_legacy_accel(reg_u16(&app_regs.REG_MOTOR0_NOMINAL_STEP_INTERVAL, i),
				                    reg_u16(&app_regs.REG_MOTOR0_MAXIMUM_STEP_INTERVAL, i),
				                    reg_u16(&app_regs.REG_MOTOR0_STEP_ACCELERATION_INTERVAL, i));
			refresh_motor_profile(i);   /* (re)stage with the new value, or nothing while homing */
			return;
		}
	}
	if (motion_stage_busy()) {
		uint8_t i = motion_stage_step();
		if (i != 0xFF) stage_done(i);
		return;
	}
	uint8_t pend = reg_pending | quick_pending;
	if (!pend) return;
	for (uint8_t k = 0; k < MOTION_MOTORS; k++) {
		uint8_t i = (uint8_t)((stage_next + k) & (MOTION_MOTORS - 1));
		uint8_t bit = (uint8_t)(1u << i);
		if (!(pend & bit)) continue;
		stage_next = (uint8_t)(i + 1);
		if (quick_pending & bit) {
			quick_pending &= (uint8_t)~bit;
			quick_movement_stage(i);
		} else {
			reg_pending &= (uint8_t)~bit;
			motion_stage_begin_us(i, reg_u16(&app_regs.REG_MOTOR0_NOMINAL_STEP_INTERVAL, i),
			                      reg_u16(&app_regs.REG_MOTOR0_MAXIMUM_STEP_INTERVAL, i),
			                      (&app_regs.REG_MOTOR0_ACCELERATION)[i]);
		}
		if (!motion_stage_busy()) stage_done(i);   /* nothing changed */
		return;
	}
}

void refresh_motor_limits(uint8_t i)
{
	if (i >= MOTION_MOTORS) return;
	motion_set_limits(i, (&app_regs.REG_MOTOR0_MIN_STEPS_INTEGRATION)[i],
	                     (&app_regs.REG_MOTOR0_MAX_STEPS_INTEGRATION)[i]);
}

bool initialize_motors(void)
{
	motion_init(app_regs.REG_ACCUMULATED_STEPS);
	homing_init();
	for (uint8_t i = 0; i < MOTION_MOTORS; i++) {
		load_motor_profile(i);
		refresh_motor_limits(i);
	}
	return true;
}

/************************************************************************/
/* Start & stop                                                         */
/************************************************************************/
void stop_rotation(uint8_t i)
{
	if (i >= MOTION_MOTORS) return;
	motion_request_stop(i);
	led_port[i]->OUTCLR = (1 << led_pin[i]);
}

bool if_moving_stop_rotation(uint8_t i)
{
	if (i >= MOTION_MOTORS) return false;
	if (motion_is_running(i)) {
		stop_rotation(i);
		return true;
	}
	return false;
}

bool motor_is_moving(uint8_t i)
{
	return i < MOTION_MOTORS && motion_is_running(i);
}

void send_motors_stopped_event(uint8_t motor_stop_bit_mask)
{
	app_regs.REG_MOTORS_STOPPED = (uint8_t)(motor_stop_bit_mask << 4);
	for (uint8_t i = 0; i < MOTION_MOTORS; i++) {
		if (!motion_is_running(i)) app_regs.REG_MOTORS_STOPPED |= (uint8_t)(1 << i);
	}
	core_func_send_event(ADD_REG_MOTORS_STOPPED, true);
}

int32_t user_sent_request(int32_t requested_steps, uint8_t i)
{
	if (i >= MOTION_MOTORS) return 0;
	return motion_request(i, requested_steps);
}


/************************************************************************/
/* homing.h platform functions                                          */
/************************************************************************/
bool homing_hal_input_high(uint8_t input)
{
	switch (input) {
		case 0:  return read_INPUT0 ? true : false;
		case 1:  return read_INPUT1 ? true : false;
		case 2:  return read_INPUT2 ? true : false;
		default: return read_INPUT3 ? true : false;
	}
}

/* Runs in the planner's slot, as the one profile change homing makes in that
 * tick (homing.c); admission control reserves MOTION_SLOT_HOMING_US for it. */
void homing_hal_restore_profile(uint8_t i)
{
	if (i < MOTION_MOTORS) load_motor_profile(i);
}

bool motor_driver_off(uint8_t i)
{
	switch (i) {
		case 0:  return read_DRIVE_ENABLE_M0 ? true : false;
		case 1:  return read_DRIVE_ENABLE_M1 ? true : false;
		case 2:  return read_DRIVE_ENABLE_M2 ? true : false;
		default: return read_DRIVE_ENABLE_M3 ? true : false;
	}
}
