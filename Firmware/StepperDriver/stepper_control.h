/*
 * stepper_control.h - AVR glue between the Harp application and the motion
 * engine (motion.h). Keeps the function names the rest of the application
 * already uses.
 */
#ifndef _STEPPER_CONTROL_H_
#define _STEPPER_CONTROL_H_
#include <avr/io.h>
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
#include "motion.h"

#define MOTORS_QUANTITY MOTION_MOTORS

/* Initialise the engine; call once from core_callback_initialize_hardware(). */
bool initialize_motors(void);
/* True when the motor's driver is not enabled (moves are refused). */
bool motor_driver_off(uint8_t i);

/* Re-read a motor's speed registers into the engine (after a register write).
 * The update is staged over the next command slots; the motor starts no move
 * until it is done (see stepper_control.c). */
void refresh_motor_profile(uint8_t motor_index);
/* For the speed register write handlers, before storing the value: false if
 * the motor's profile is locked by a Quick move, or if the motor is moving and
 * would no longer fit the CPU budget at the new cruise speed. */
bool profile_write_allowed(uint8_t motor_index, uint16_t nominal_us, uint16_t start_us);
/* Quick moves: stage the motor's profile from its Quick registers (cost: its
 * step interrupt cost at the Quick cruise speed); the registers stay locked
 * (quick_profile_busy) until the profile is applied. */
void quick_profile_request(uint8_t motor_index, uint16_t cost);
bool quick_profile_busy(uint8_t motor_index);
/* StepAccelerationInterval (deprecated) was written: convert it to Acceleration
 * in a staged step of its own, then stage the profile. An Acceleration write
 * cancels a conversion not done yet (the latest write wins). */
void legacy_accel_request(uint8_t motor_index);
void legacy_accel_cancel(uint8_t motor_index);
/* One step of a staged profile update. Call once per core slot without the
 * planner and without a periodic event (app.c). */
void profile_stage_tick(void);
/* Re-read a motor's travel-limit registers into the engine. */
void refresh_motor_limits(uint8_t motor_index);

/* Stop at the next pulse (position stays exact). Safe from any interrupt. */
void stop_rotation(uint8_t motor_index);
/* Stop if moving; returns true if it was moving. */
bool if_moving_stop_rotation(uint8_t motor_index);
/* True while a move is in progress. */
bool motor_is_moving(uint8_t motor_index);

/* Emit the MotorStopped event for the motors in the mask. */
void send_motors_stopped_event(uint8_t motor_stop_bit_mask);

/* Apply a relative request; returns the part to re-issue later. 1 ms context. */
int32_t user_sent_request(int32_t requested_steps, uint8_t motor_index);

#endif /* _STEPPER_CONTROL_H_ */
