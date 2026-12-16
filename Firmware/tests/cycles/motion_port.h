/* motion_port.h for the cycle benchmark: motion.c on a simulated ATmega128
 * (simavr), with a HAL that only records whether the pulse timer runs.
 * The ATmega128 has a 2-byte PC like the ATxmega128A1U, so calls and returns
 * cost the same; the XMEGA is a cycle or so faster on some loads, stores and
 * pushes, so these counts are a slight overestimate of the board's. */
#ifndef MOTION_PORT_H
#define MOTION_PORT_H
#include <stdint.h>
#ifndef bool
	#define bool uint8_t
#endif
#ifndef true
	#define true 1
	#define false 0
#endif
#include <avr/io.h>
#include <avr/interrupt.h>
#include <avr/pgmspace.h>
#include <util/atomic.h>
#define MOTION_ATOMIC() ATOMIC_BLOCK(ATOMIC_RESTORESTATE)
#define MOTION_ROM          PROGMEM
#define MOTION_ROM_U16(p)   pgm_read_word(p)
void motion_hal_start(uint8_t i, uint16_t period_ticks, bool dir_positive);
void motion_hal_set_period(uint8_t i, uint16_t period_ticks);
bool motion_hal_timer_running(uint8_t i);
void motion_hal_led(uint8_t i, bool on);
#endif
