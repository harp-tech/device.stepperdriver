#include "quick_movement.h"
#include "stepper_control.h"
#include "app_ios_and_regs.h"

extern AppRegs app_regs;

typedef struct { float pulse_um, speed_mm_s, start_mm_s, accel_m_s2, distance_mm; } quick_regs_t;

static bool quick_regs(uint8_t motor_index, quick_regs_t *q)
{
	if (motor_index == 1) {
		q->pulse_um = app_regs.REG_MOTOR1_QUICK_PULSE_DISTANCE;
		q->speed_mm_s = app_regs.REG_MOTOR1_QUICK_NOMINAL_SPEED;
		q->start_mm_s = app_regs.REG_MOTOR1_QUICK_START_SPEED;
		q->accel_m_s2 = app_regs.REG_MOTOR1_QUICK_ACCELERATION;
		q->distance_mm = app_regs.REG_MOTOR1_QUICK_DISTANCE;
	} else if (motor_index == 2) {
		q->pulse_um = app_regs.REG_MOTOR2_QUICK_PULSE_DISTANCE;
		q->speed_mm_s = app_regs.REG_MOTOR2_QUICK_NOMINAL_SPEED;
		q->start_mm_s = app_regs.REG_MOTOR2_QUICK_START_SPEED;
		q->accel_m_s2 = app_regs.REG_MOTOR2_QUICK_ACCELERATION;
		q->distance_mm = app_regs.REG_MOTOR2_QUICK_DISTANCE;
	} else {
		return false;
	}
	return q->pulse_um > 0.0f && q->speed_mm_s > 0.0f && q->start_mm_s > 0.0f && q->accel_m_s2 > 0.0f;
}

/* mm/s -> pulses/s: (mm/s * 1000 um/mm) / (um/pulse); m/s^2 -> pulses/s^2: * 1e6 / (um/pulse).
 * The speeds use the table reciprocal (relative error < 3e-5); the pulse count an exact divide. */
bool quick_movement_prepare(uint8_t motor_index, int32_t *pulses, uint16_t *cost)
{
	quick_regs_t q;
	if (!quick_regs(motor_index, &q)) return false;
	float n = q.distance_mm * 1000.0f / q.pulse_um;
	if (n > 2.0e9f || n < -2.0e9f) return false;
	*pulses = (int32_t)(n < 0 ? n - 0.5f : n + 0.5f);
	float vmax = q.speed_mm_s * 1000.0f * motion_recip_fast(q.pulse_um);
	float v0   = q.start_mm_s * 1000.0f * motion_recip_fast(q.pulse_um);
	*cost = motion_cost_permille(vmax > v0 ? vmax : v0);    /* the profile clamps vmax >= v0 */
	return true;
}

void quick_movement_stage(uint8_t motor_index)
{
	quick_regs_t q;
	if (!quick_regs(motor_index, &q)) return;    /* registers are locked while staging: not expected */
	float k = 1000.0f * motion_recip_fast(q.pulse_um);
	motion_stage_begin(motor_index, q.start_mm_s * k, q.speed_mm_s * k, q.accel_m_s2 * 1000.0f * k);
}
