# /// script
# requires-python = ">=3.10"
# dependencies = ["harp>=0.5", "pyserial"]
# ///
"""Step 11: get a rig ready for motion tests: home every axis with the firmware's
HomeMotors, set travel limits inside the stage travel, and move each axis to a start
position. The drivers stay enabled (disabling one forgets its homing), so run the
motion scripts with their --keep-enabled option, and `--disable` at the end:

    uv run 11_home_rig.py --port <port>                       # defaults: the rig described below
    uv run 10_planner_timing.py --port <port> ... --keep-enabled
    uv run 11_home_rig.py --port <port> --disable             # drivers off when done

Defaults describe the test rig: endstop n on input n at the negative end of travel,
line high when triggered (optical), 30 mm stages, lead 2 / 4 / 4 / 2 mm per revolution
on motors 0-3, 200-step motors. Speeds are given in mm/s so they mean the same on both
lead screws.
"""
import argparse
import sys
import time

from stepper import (add_interlock_arg, add_port_arg, configure_motor, disable, enable, move_relative,
                     open_stepper, positions, read, set_interlock, sd, wait_stopped, write)

MICROSTEPS = {0: 8, 1: 16, 2: 32, 3: 64}       # MicrostepResolution register value -> microsteps

p = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
add_port_arg(p)
add_interlock_arg(p)
p.add_argument("--motors", default="0,1,2,3")
p.add_argument("--lead-mm", default="2,4,4,2", help="mm per revolution, one per motor 0-3")
p.add_argument("--travel-mm", type=float, default=30.0)
p.add_argument("--active", choices=["high", "low"], default="high", help="input line level when triggered")
p.add_argument("--positive", action="store_true", help="the endstops are at the positive end")
p.add_argument("--search-mm-s", type=float, default=12.5, help="homing search speed")
p.add_argument("--slow-mm-s", type=float, default=2.5, help="homing final approach speed")
p.add_argument("--margin-mm", type=float, default=0.25, help="travel limits this far inside home and the far end")
p.add_argument("--far-margin-mm", type=float, default=2.0)
p.add_argument("--start-mm", type=float, default=3.0, help="where to leave each axis")
p.add_argument("--disable", action="store_true", help="only switch the drivers off")
args = p.parse_args()

motors = [int(m) for m in args.motors.split(",")]
mask = sum(1 << m for m in motors)
dev = open_stepper(args.port)
if args.disable:
    disable(dev, mask)
    print("drivers off; positions", positions(dev))
    dev.close()
    sys.exit(0)
set_interlock(dev, args.interlock)

lead = [float(x) for x in args.lead_mm.split(",")]
micro = [MICROSTEPS.get(int(read(dev, getattr(sd, f"Motor{m}MicrostepResolution"))), 8) for m in range(4)]
mm = [lead[m] / (200 * micro[m]) for m in range(4)]            # mm per pulse
us = lambda m, mm_s: max(10, min(16000, round(1e6 * mm[m] / mm_s)))
sign = -1 if args.positive else 1                              # direction away from the endstops


def array(reg, cls, values):
    cur = [int(v) for v in read(dev, reg).payload_array]
    for m in motors:
        cur[m] = values[m]
    write(dev, reg, cls(motor0=cur[0], motor1=cur[1], motor2=cur[2], motor3=cur[3]))


cfg = [m | (0x10 if args.positive else 0) | (0x20 if args.active == "low" else 0) for m in range(4)]
array(sd.HomingConfig, sd.HomingConfigPayload, cfg)
array(sd.HomingStepInterval, sd.HomingStepIntervalPayload, [us(m, args.search_mm_s) for m in range(4)])
array(sd.HomingSlowStepInterval, sd.HomingSlowStepIntervalPayload, [us(m, args.slow_mm_s) for m in range(4)])
array(sd.HomingSearchDistance, sd.HomingSearchDistancePayload, [round((args.travel_mm + 2.5) / mm[m]) for m in range(4)])
array(sd.HomingBackoff, sd.HomingBackoffPayload, [round(1.0 / mm[m]) for m in range(4)])
for m in motors:
    write(dev, getattr(sd, f"Input{m}OpMode"), 0)              # event only: leaving a sensor must not stop moves
    configure_motor(dev, m, step_interval_us=us(m, args.search_mm_s), start_interval_us=2000, accel_steps_s2=100000)
enable(dev, mask)
time.sleep(0.3)

t0 = time.time()
write(dev, sd.HomeMotors, mask)
while time.time() - t0 < 60:
    time.sleep(0.05)
    st = read(dev, sd.HomingState)
    if int(st.homing) & mask == 0 and time.time() - t0 > 0.2:
        break
homed = int(read(dev, sd.HomingState).homed)
if homed & mask != mask:
    write(dev, sd.StopMotors, mask)
    sys.exit(f"homing failed: homed {homed:#x} of {mask:#x} after {time.time() - t0:.1f} s")
print(f"homed {mask:#x} in {time.time() - t0:.1f} s")

for m in motors:
    lo, hi = round(args.margin_mm / mm[m]), round((args.travel_mm - args.far_margin_mm) / mm[m])
    if args.positive:
        lo, hi = -hi, -lo
    write(dev, getattr(sd, f"Motor{m}MinPosition"), lo)
    write(dev, getattr(sd, f"Motor{m}MaxPosition"), hi)
    configure_motor(dev, m, step_interval_us=us(m, 10.0), start_interval_us=2000, accel_steps_s2=100000)
pos = positions(dev)
for m in motors:
    move_relative(dev, m, sign * round(args.start_mm / mm[m]) - pos[m])
for m in motors:
    wait_stopped(dev, m)
print("travel limits set; mm per pulse", [round(x, 6) for x in mm], "; positions", positions(dev),
      "(drivers left enabled)")
dev.close()
