#include "hwbp_core.h"
#include <avr/pgmspace.h>
#include "hwbp_core_regs.h"
#include "hwbp_core_types.h"

#include "app.h"
#include "app_funcs.h"
#include "app_ios_and_regs.h"

#ifndef F_CPU
#define F_CPU 32000000
#endif
#include <util/delay.h>

#include "i2c.h"
#include "stepper_control.h"
#include "homing.h"

#ifndef HW_VERSION_H
#define HW_VERSION_H 1
#endif
#ifndef HW_VERSION_L
#define HW_VERSION_L 0
#endif

/************************************************************************/
/* Declare application registers                                        */
/************************************************************************/
extern AppRegs app_regs;
extern uint8_t app_regs_type[];
extern uint16_t app_regs_n_elements[];
extern uint8_t *app_regs_pointer[];
extern void (* const app_func_rd_pointer[])(void) PROGMEM;
extern bool (* const app_func_wr_pointer[])(void*) PROGMEM;

/************************************************************************/
/* Initialize app                                                       */
/************************************************************************/
static const uint8_t default_device_name[] = "StepperDriver";

void hwbp_app_initialize(void)
{
    /* Define versions. The hardware version describes the PCB revision the image is
       built for (1.0 default, 1.1 for the boards with enable-line/USB-C protection);
       the Makefile sets it with `make HW=1.1`, Microchip Studio users edit the defaults. */
    uint8_t hwH = HW_VERSION_H;
    uint8_t hwL = HW_VERSION_L;
    uint8_t fwH = 1;
    uint8_t fwL = 0;
    uint8_t ass = 0;
    
   	/* Start core */
    core_func_start_core(
        1130,
        hwH, hwL,
        fwH, fwL,
        ass,
        (uint8_t*)(&app_regs),
        APP_NBYTES_OF_REG_BANK,
        APP_REGS_ADD_MAX - APP_REGS_ADD_MIN + 1,
        default_device_name,
		  true,	// This device is able to repeat the harp timestamp clock
		  false,	// The device is not able to generate the harp timestamp clock
		  0		// Default timestamp offset
    );
}

/************************************************************************/
/* Handle if a catastrophic error occur                                 */
/************************************************************************/
void core_callback_catastrophic_error_detected(void)
{
	/* Stop all motors */
	timer_type0_stop(&TCC0);
	timer_type0_stop(&TCD0);
	timer_type0_stop(&TCE0);
	timer_type0_stop(&TCF0);
	
	/* Disable motor drivers */
	clr_DRIVE_ENABLE_M0;
	clr_DRIVE_ENABLE_M1;
	clr_DRIVE_ENABLE_M2;
	clr_DRIVE_ENABLE_M3;
	
	/* Turn LEDs off */
	clr_LED_M0;
	clr_LED_M1;
	clr_LED_M2;
	clr_LED_M3;
	set_LED_POWER;
	
	/* Blink State LED forever in case of catastrophic error */
	while(1)
	{
		tgl_LED_STATE;
		_delay_ms(50*2);
	}
}

/************************************************************************/
/* User functions                                                       */
/************************************************************************/
/* Add your functions here or load external functions if needed */

/************************************************************************/
/* Initialization Callbacks                                             */
/************************************************************************/
void core_callback_define_clock_default(void) {}

#define T_STARTUP_ON  0/*50*/
#define T_STARTUP_OFF 0

extern i2c_dev_t digi_pot_M0_M1;
extern i2c_dev_t digi_pot_M2_M3;

uint8_t i2c_test;

void core_callback_initialize_hardware(void)
{
	/* Initialize IOs */
	/* Don't delete this function!!! */
	init_ios();
	
	/* Initialize hardware */
	
	/* LED startup sequence */
	for (uint8_t i = 0; i < 4; i++)
	{
		set_LED_M0;  _delay_ms(T_STARTUP_ON); clr_LED_M0;  _delay_ms(T_STARTUP_OFF);
		set_LED_M1;  _delay_ms(T_STARTUP_ON); clr_LED_M1;  _delay_ms(T_STARTUP_OFF);
		set_LED_M2;  _delay_ms(T_STARTUP_ON); clr_LED_M2;  _delay_ms(T_STARTUP_OFF);
		set_LED_M3;  _delay_ms(T_STARTUP_ON); clr_LED_M3;  _delay_ms(T_STARTUP_OFF);
		set_LED_POWER;  _delay_ms(T_STARTUP_ON); clr_LED_POWER;  _delay_ms(T_STARTUP_OFF);
		set_LED_STATE;  _delay_ms(T_STARTUP_ON); clr_LED_STATE;  _delay_ms(T_STARTUP_OFF);
	}
	_delay_ms(T_STARTUP_ON*2);

	for (uint8_t i = 0; i < 2; i++)
	{
		set_LED_M0;
		set_LED_M1;
		set_LED_M2;
		set_LED_M3;
		set_LED_POWER;
		set_LED_STATE;
		_delay_ms(T_STARTUP_ON*2);
		
		clr_LED_M0;
		clr_LED_M1;
		clr_LED_M2;
		clr_LED_M3;
		clr_LED_POWER;
		clr_LED_STATE;
		_delay_ms(T_STARTUP_ON*2);
	}
	
	_delay_ms(500);
	set_LED_POWER;
	
	/* Initialize I2C */
	i2c0_init();
	digi_pot_M0_M1.add = 0x2C;
	digi_pot_M2_M3.add = 0x2D;
	
	/* Initialize motor control */
	if (initialize_motors() == false)
	{
		while (1)
		{
			_delay_ms(100);
			tgl_LED_STATE;
		}
	}
	
	/* Remove interrupts from inputs */
	/* The registers will configure accordingly */
	io_pin2in(&PORTK, 5, PULL_IO_UP, SENSE_IO_NO_INT_USED);              // INPUT0
	io_pin2in(&PORTQ, 2, PULL_IO_UP, SENSE_IO_NO_INT_USED);              // INPUT1
	io_pin2in(&PORTC, 5, PULL_IO_UP, SENSE_IO_NO_INT_USED);              // INPUT2
	io_pin2in(&PORTH, 7, PULL_IO_UP, SENSE_IO_NO_INT_USED);              // INPUT3	
	io_set_int(&PORTK, INT_LEVEL_OFF, 0, (1<<5), false);                 // INPUT0
	io_set_int(&PORTQ, INT_LEVEL_OFF, 0, (1<<2), false);                 // INPUT1
	io_set_int(&PORTC, INT_LEVEL_OFF, 0, (1<<5), false);                 // INPUT2
	io_set_int(&PORTH, INT_LEVEL_OFF, 0, (1<<7), false);                 // INPUT3
	
	/* Initialize encoders */
	/* Set up quadrature decoding event */
	EVSYS_CH0MUX = EVSYS_CHMUX_PORTD_PIN4_gc;
	EVSYS_CH4MUX = EVSYS_CHMUX_PORTE_PIN4_gc;
	EVSYS_CH2MUX = EVSYS_CHMUX_PORTF_PIN4_gc;
	EVSYS_CH0CTRL = EVSYS_QDEN_bm | EVSYS_DIGFILT_2SAMPLES_gc;
	EVSYS_CH4CTRL = EVSYS_QDEN_bm | EVSYS_DIGFILT_2SAMPLES_gc;
	EVSYS_CH2CTRL = EVSYS_QDEN_bm | EVSYS_DIGFILT_2SAMPLES_gc;			
	/* Stop and reset timer */
	TCD1_CTRLA = TC_CLKSEL_OFF_gc;
	TCE1_CTRLA = TC_CLKSEL_OFF_gc;
	TCF1_CTRLA = TC_CLKSEL_OFF_gc;
	TCD1_CTRLFSET = TC_CMD_RESET_gc;
	TCE1_CTRLFSET = TC_CMD_RESET_gc;
	TCF1_CTRLFSET = TC_CMD_RESET_gc;			
	/* Configure timer */
	TCD1_CTRLD = TC_EVACT_QDEC_gc | TC_EVSEL_CH0_gc;
	TCE1_CTRLD = TC_EVACT_QDEC_gc | TC_EVSEL_CH4_gc;
	TCF1_CTRLD = TC_EVACT_QDEC_gc | TC_EVSEL_CH2_gc;
	TCD1_PER = 0xFFFF;
	TCE1_PER = 0xFFFF;
	TCF1_PER = 0xFFFF;
	TCD1_CNT = 0x8000;
	TCE1_CNT = 0x8000;
	TCF1_CNT = 0x8000;			
	/* Start timer */
	TCD1_CTRLA = TC_CLKSEL_DIV1_gc;
	TCE1_CTRLA = TC_CLKSEL_DIV1_gc;
	TCF1_CTRLA = TC_CLKSEL_DIV1_gc;
}

/* Functions core_callback_reset_registers(void) and
   core_callback_registers_were_reinitialized(void) moved to file regs_reset_and_init.c
*/

/************************************************************************/
/* Callbacks: Visualization                                             */
/************************************************************************/
void core_callback_visualen_to_on(void)
{
	
}

void core_callback_visualen_to_off(void)
{
	/* Clear all the enabled indicators */
}

/************************************************************************/
/* Callbacks: Change on the operation mode                              */
/************************************************************************/
void core_callback_device_to_standby(void)
{
	stop_rotation(0);
	stop_rotation(1);
	stop_rotation(2);
	stop_rotation(3);
}
void core_callback_device_to_active(void) {}
void core_callback_device_to_enchanced_active(void) {}
void core_callback_device_to_speed(void) {}

/************************************************************************/
/* Callbacks: 1 ms timer                                                */
/************************************************************************/
#define MOTOR_ENABLED_LED_PULSE_DURATION_MS 50
#define ENABLE_DEVICE_DEBOUCE_PERIOD_MS 250

/* Counts the core's 500 us slots, reset to 0 every second. Slot n runs
 * core_callback_t_1ms (the motion planner) when n is even, so periodic events
 * (Encoders, AccumulatedSteps) are sent on odd counts: the slots without the
 * planner. Sending them with the planner costs ~57 us of a slot that is
 * already the busiest (measured, tests/hw/10_planner_timing.py --events 3). */
uint16_t acquisition_counter = 0;

extern uint8_t enable_counter;
extern void enable_motors (void);

/* Relative pulses requested by the host, applied by the 1 ms callback. */
int32_t user_requested_steps[MOTORS_QUANTITY];
/* Absolute targets: resolved against the exact position once the motor is idle. */
bool    absolute_pending[MOTORS_QUANTITY];
int32_t absolute_target[MOTORS_QUANTITY];

extern uint8_t encoders_enabled_mask;

/* Periodic events due in this slot (acquisition_counter is advanced in before_exec). */
static bool encoders_event_due(void)
{
	return encoders_enabled_mask &&
		((app_regs.REG_ENCODERS_UPDATE_RATE == GM_RATE_500HZ && ((acquisition_counter & 3) == 1)) ||
		 (app_regs.REG_ENCODERS_UPDATE_RATE == GM_RATE_250HZ && ((acquisition_counter & 7) == 1)) ||
		 (app_regs.REG_ENCODERS_UPDATE_RATE == GM_RATE_200HZ && ((acquisition_counter % 10) == 1)) ||
		 (app_regs.REG_ENCODERS_UPDATE_RATE == GM_RATE_100HZ && ((acquisition_counter % 20) == 1)));
}

static bool steps_event_due(void)
{
	return (app_regs.REG_ACCUMULATED_STEPS_UPDATE_RATE == GM_AS_RATE_10HZ  && ((acquisition_counter % 200) == 1)) ||
	       (app_regs.REG_ACCUMULATED_STEPS_UPDATE_RATE == GM_AS_RATE_50HZ  && ((acquisition_counter % 40)  == 1)) ||
	       (app_regs.REG_ACCUMULATED_STEPS_UPDATE_RATE == GM_AS_RATE_100HZ && ((acquisition_counter % 20)  == 1));
}

#ifdef MOTION_PROFILE_1MS
static void prof_start_slot(void);
#endif
void core_callback_t_before_exec(void)
{
#ifdef MOTION_PROFILE_1MS
	prof_start_slot();
#endif
	acquisition_counter++;

	/* Staged profile updates (stepper_control.c): one step per slot without the
	 * planner (odd count) and without a periodic event, ~20-40 us each. */
	if ((acquisition_counter & 1) && !encoders_event_due() && !steps_event_due())
		profile_stage_tick();
	
	if (encoders_enabled_mask)
	{
		if (encoders_event_due())
		{
			if (encoders_enabled_mask & B_ENCODER2)
			{
				int16_t timer_tcd1_cnt = TCD1_CNT;
				
				if (timer_tcd1_cnt > 32768)
					app_regs.REG_ENCODERS[2] = 0xFFFF - timer_tcd1_cnt;
				else
					app_regs.REG_ENCODERS[2] = (32768 - timer_tcd1_cnt) * -1;
			}
			
			if (encoders_enabled_mask & B_ENCODER0)			
			{
				int16_t timer_tce1_cnt = TCE1_CNT;
				
				if (timer_tce1_cnt > 32768)
					app_regs.REG_ENCODERS[0] = 0xFFFF - timer_tce1_cnt;
				else
					app_regs.REG_ENCODERS[0] = (32768 - timer_tce1_cnt) * -1;
			}			
			
			if (encoders_enabled_mask & B_ENCODER1)
			{			
				int16_t timer_tcf1_cnt = TCF1_CNT;
				
				if (timer_tcf1_cnt > 32768)
					app_regs.REG_ENCODERS[1] = 0xFFFF - timer_tcf1_cnt;
				else
					app_regs.REG_ENCODERS[1] = (32768 - timer_tcf1_cnt) * -1;
			}
			
			core_func_send_event(ADD_REG_ENCODERS, true);
		}
	}
	
	if (enable_counter)
	{
		if ((read_EMERGENCY == false && app_regs.REG_EMERGENCY_DETECTION_MODE == GM_CLOSED) || (read_EMERGENCY == true && app_regs.REG_EMERGENCY_DETECTION_MODE == GM_OPEN))
		{		
			if ((acquisition_counter % 20) == 0) // 100 Hz meaning 10 ms period
			{
				enable_counter++;
			
				if (enable_counter > ENABLE_DEVICE_DEBOUCE_PERIOD_MS / 10)
				{
					enable_counter = 0;
				
					enable_motors();
				}
			}
		}
		else
		{
			enable_counter = 1;
		}
	}
	
	/* Notify moves that finished or were stopped since the last millisecond */
	/* Homing legs stop many times; HomingState reports the outcome instead. The
	   last leg's stop can surface just after homing ends, so stay quiet one more ms. */
	static uint8_t homing_was_active = 0;
	uint8_t homing_now = homing_active_mask();
	uint8_t motors_mask = motion_take_stopped_mask() & (uint8_t)~(homing_now | homing_was_active);
	homing_was_active = homing_now;
	if (motors_mask)
	{
		send_motors_stopped_event(motors_mask);
	}
	
	if (homing_take_changed())
	{
		app_regs.REG_HOMING_STATE = homing_state();
		core_func_send_event(ADD_REG_HOMING_STATE, true);
	}
	
	if (core_bool_is_visual_enabled())
	{
		if (acquisition_counter == 2)
		{
			if (read_DRIVE_ENABLE_M0 == false) set_LED_M0;
			if (read_DRIVE_ENABLE_M1 == false) set_LED_M1;
			if (read_DRIVE_ENABLE_M2 == false) set_LED_M2;
			if (read_DRIVE_ENABLE_M3 == false) set_LED_M3;
		}
	}
		
	if (acquisition_counter == 2 + MOTOR_ENABLED_LED_PULSE_DURATION_MS / 2)
	{
		if (read_DRIVE_ENABLE_M0 == false && TCC0_CTRLA == 0) clr_LED_M0;
		if (read_DRIVE_ENABLE_M1 == false && TCD0_CTRLA == 0) clr_LED_M1;
		if (read_DRIVE_ENABLE_M2 == false && TCE0_CTRLA == 0) clr_LED_M2;
		if (read_DRIVE_ENABLE_M3 == false && TCF0_CTRLA == 0) clr_LED_M3;
	}
}
#ifdef MOTION_PROFILE_1MS
static void prof_slot_end(void);
#endif
void core_callback_t_after_exec(void)
{
	if (app_regs.REG_ACCUMULATED_STEPS_UPDATE_RATE != GM_AS_DISABLED)
	{	
		if (steps_event_due())
		{
			core_func_send_event(ADD_REG_ACCUMULATED_STEPS, true);
		}
	}
#ifdef MOTION_PROFILE_1MS
	prof_slot_end();
#endif
}
void core_callback_t_new_second(void)
{
	acquisition_counter = 0;
}
#ifdef MOTION_PROFILE_1MS
/* Slot timing instrumentation, only in builds made with -DMOTION_PROFILE_1MS
 * (release builds leave it out). The Harp core runs
 * its callbacks in one timer interrupt every 500 us and halts the device
 * (core_func_catastrophic_error_detected) if a slot overruns into the next one.
 *
 * The core's slots are not all 500 us: TCC1 runs at 32 MHz / 1024 (32 us per tick,
 * period 31250 = 1 s) and each compare advances CCA by 15 or 16 ticks (480 or
 * 512 us, table _500us_cca_values). The overflow (once a second) starts a slot of
 * its own that runs the 1 ms callback too, with CCA = 14 (448 us after the
 * overflow), right after a compare slot that started 1 tick before the overflow.
 * The deadline of every slot is the next compare event, not 500 us after the
 * callbacks start.
 *
 * This build takes over TCF1 (encoder 1's quadrature counter: encoder 1 does not
 * work in this build) as a free-running 0.25 us clock, and captures the TCC1
 * compare (event channel 6 -> TCF1 CCA) and overflow (channel 7 -> TCF1 CCB)
 * events in it, so the slot start event is timed exactly. Read back through
 * Reserved8..15 (registers 121..128; reads clear the max/min):
 *   121 longest core_callback_t_1ms, 0.25 us ticks
 *   122 longest slot, before_exec entry to after_exec exit, 0.25 us ticks
 *   123 ticks per 500 us (2000), to convert the others
 *   124 longest entry latency, slot start event to before_exec entry
 *   125 smallest margin, after_exec exit to the slot's deadline, compare slots
 *   126 the same, overflow (1 s) slots; 0xFFFF if none had a deadline. This one
 *       reads up to one TCC1 tick (32 us) low: a slot counted late here did
 *       not halt the device, so the overflow event comes about a tick before
 *       the count the deadline is measured from
 *   127 slots that ended past their deadline (only an overflow slot can report it)
 *   128 overflow slots measured */
volatile uint16_t prof_t1ms_max;
volatile uint16_t prof_slot_max;
volatile uint16_t prof_slot_ticks = 2000;
volatile uint16_t prof_lat_max;
volatile uint16_t prof_margin_min = 0xFFFF;
volatile uint16_t prof_margin_ovf_min = 0xFFFF;
volatile int16_t  prof_late;
volatile int16_t  prof_ovf_slots;
static uint16_t prof_t1ms_start, prof_slot_start, prof_deadline, prof_cca_prev;
static uint8_t  prof_has_deadline, prof_is_ovf, prof_ready;

#define PROF_TC1_TICKS   128u                                  /* TCF1 ticks per TCC1 tick */
#define PROF_TCC1_PER    31249u
#define PROF_CTRLD       (TC_EVACT_CAPT_gc | TC_EVSEL_CH6_gc)  /* CCA <- CH6, CCB <- CH7 */

/* (Re)claim TCF1 from the encoder setup. Interrupts must be off. */
static void prof_claim(void)
{
	if (TCF1.CTRLD == PROF_CTRLD && TCF1.CTRLA == TC_CLKSEL_DIV8_gc) return;
	TCF1.CTRLA = TC_CLKSEL_OFF_gc;
	TCF1.CTRLFSET = TC_CMD_RESET_gc;
	EVSYS.CH6MUX = EVSYS_CHMUX_TCC1_CCA_gc;
	EVSYS.CH7MUX = EVSYS_CHMUX_TCC1_OVF_gc;
	EVSYS.CH6CTRL = 0;
	EVSYS.CH7CTRL = 0;
	TCF1.PER = 0xFFFF;
	TCF1.CTRLB = TC1_CCAEN_bm | TC1_CCBEN_bm;   /* normal mode, both channels capture */
	TCF1.CTRLD = PROF_CTRLD;
	TCF1.CTRLA = TC_CLKSEL_DIV8_gc;
	prof_ready = 0;
}

static uint16_t prof_now(void)
{
	uint8_t sreg = SREG;   /* 16-bit timer reads go through the shared TEMP byte */
	cli();
	prof_claim();
	uint16_t v = TCF1.CNT;
	SREG = sreg;
	return v;
}

static void prof_start_slot(void)
{
	uint8_t sreg = SREG;
	cli();
	prof_claim();
	uint16_t now = TCF1.CNT;
	uint16_t cca = TCC1.CCA;   /* already advanced by the core: this slot's deadline */
	uint16_t eva = 0, evb = 0;
	uint8_t  ha = 0, hb = 0;
	while (TCF1.INTFLAGS & TC1_CCAIF_bm) { eva = TCF1.CCA; ha = 1; }   /* drain the capture FIFOs */
	while (TCF1.INTFLAGS & TC1_CCBIF_bm) { evb = TCF1.CCB; hb = 1; }
	SREG = sreg;

	prof_slot_start = now;
	prof_has_deadline = 0;
	prof_is_ovf = (uint8_t)(prof_ready && cca < prof_cca_prev);   /* CCA restarted: overflow slot */
	uint16_t ev = 0, d_ticks = 0;
	if (prof_is_ovf) {
		if (hb) { ev = evb; d_ticks = cca; prof_has_deadline = 1; }   /* overflow at TCC1 count 0 */
	} else if (prof_ready && ha && cca <= PROF_TCC1_PER) {
		ev = eva; d_ticks = (uint16_t)(cca - prof_cca_prev); prof_has_deadline = 1;
	}
	if (prof_has_deadline) {
		uint16_t lat = (uint16_t)(now - ev);
		uint16_t d = (uint16_t)(d_ticks * PROF_TC1_TICKS);
		if (lat > prof_lat_max) prof_lat_max = lat;
		if (lat >= d) prof_has_deadline = 0;   /* started after the compare: the core will not see it */
		prof_deadline = (uint16_t)(ev + d);
	}
	prof_cca_prev = cca;
	prof_ready = 1;
}

static void prof_start_1ms(void)  { prof_t1ms_start = prof_now(); }

static void prof_end_1ms(void)
{
	uint16_t dt = (uint16_t)(prof_now() - prof_t1ms_start);
	if (dt > prof_t1ms_max) prof_t1ms_max = dt;
}

static void prof_slot_end(void)
{
	uint16_t now = prof_now();
	uint16_t dt = (uint16_t)(now - prof_slot_start);
	if (dt > prof_slot_max) prof_slot_max = dt;
	if (prof_is_ovf) prof_ovf_slots++;
	if (!prof_has_deadline) return;
	int16_t margin = (int16_t)(prof_deadline - now);
	if (margin < 0) { prof_late++; return; }
	if (prof_is_ovf) { if ((uint16_t)margin < prof_margin_ovf_min) prof_margin_ovf_min = (uint16_t)margin; }
	else             { if ((uint16_t)margin < prof_margin_min)     prof_margin_min     = (uint16_t)margin; }
}
#endif

void core_callback_t_500us(void) {}
void core_callback_t_1ms(void)
{
#ifdef MOTION_PROFILE_1MS
	prof_start_1ms();
#endif
	for (uint8_t i = 0; i < MOTORS_QUANTITY; i++)
	{
		/* Homing owns the motor: drop anything queued before it started */
		if (homing_is_active(i))
		{
			user_requested_steps[i] = 0;
			absolute_pending[i] = false;
			continue;
		}
		
		/* Absolute moves wait for an exact, settled position */
		if (absolute_pending[i])
		{
			if (motion_is_running(i))
			{
				stop_rotation(i);
			}
			else if (motion_is_idle(i))
			{
				user_requested_steps[i] += absolute_target[i] - app_regs.REG_ACCUMULATED_STEPS[i];
				absolute_pending[i] = false;
			}
		}

		if (user_requested_steps[i] != 0)
		{
			user_requested_steps[i] = user_sent_request(user_requested_steps[i], i);
		}
	}

	/* Homing state machines start their next legs, then the planner runs */
	homing_tick_1ms();
	motion_tick_1ms();
#ifdef MOTION_PROFILE_1MS
	prof_end_1ms();
#endif
}

/************************************************************************/
/* Callbacks: clock control                                             */
/************************************************************************/
void core_callback_clock_to_repeater(void) {}
void core_callback_clock_to_generator(void) {}
void core_callback_clock_to_unlock(void) {}
void core_callback_clock_to_lock(void) {}

/************************************************************************/
/* Callbacks: uart control                                              */
/************************************************************************/
void core_callback_uart_rx_before_exec(void) {}
void core_callback_uart_rx_after_exec(void) {}
void core_callback_uart_tx_before_exec(void) {}
void core_callback_uart_tx_after_exec(void) {}
void core_callback_uart_cts_before_exec(void) {}
void core_callback_uart_cts_after_exec(void) {}

/************************************************************************/
/* Callbacks: Read app register                                         */
/************************************************************************/
bool core_read_app_register(uint8_t add, uint8_t type)
{
	/* Check if it will not access forbidden memory */
	if (add < APP_REGS_ADD_MIN || add > APP_REGS_ADD_MAX)
		return false;
	
	/* Check if type matches */
	if (app_regs_type[add-APP_REGS_ADD_MIN] != type)
		return false;
	
	/* Receive data */
	((void (*)(void))pgm_read_word(&app_func_rd_pointer[add-APP_REGS_ADD_MIN]))();

	/* Return success */
	return true;
}

/************************************************************************/
/* Callbacks: Write app register                                        */
/************************************************************************/
bool core_write_app_register(uint8_t add, uint8_t type, uint8_t * content, uint16_t n_elements)
{
	/* Check if it will not access forbidden memory */
	if (add < APP_REGS_ADD_MIN || add > APP_REGS_ADD_MAX)
		return false;
	
	/* Check if type matches */
	if (app_regs_type[add-APP_REGS_ADD_MIN] != type)
		return false;

	/* Check if the number of elements matches */
	if (app_regs_n_elements[add-APP_REGS_ADD_MIN] != n_elements)
		return false;

	/* Process data and return false if write is not allowed or contains errors */
	return ((bool (*)(void*))pgm_read_word(&app_func_wr_pointer[add-APP_REGS_ADD_MIN]))(content);
}