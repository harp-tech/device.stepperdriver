# /// script
# requires-python = ">=3.10"
# dependencies = ["harp>=0.5", "pyserial"]
# ///
"""Step 10: how close the Harp core's timer slots get to their deadlines while motors move.

Needs a firmware built with -DMOTION_PROFILE_1MS (see app.c). That build borrows TCF1,
encoder 1's counter, as a 0.25 us clock that also captures the core's timer events, so
encoder 1 does not work in it. It reports through Reserved8..15 (registers 121..128).

The core runs its callbacks in a LOW-level timer interrupt and halts the device
(core_func_catastrophic_error_detected, power-cycle to recover) if a slot is still running
at the next compare event. Slots are 480 or 512 us long, and once a second the overflow
slot runs the 1 ms callback again 32 us after a compare slot did, with its deadline 448 us
after the overflow. The margin printed is the smallest time left between a slot's end and
its own deadline, measured from the timer events, so it includes entry latency.
Step the load up and stop when the margin gets small:

    uv run 10_planner_timing.py --port <port> --motors 0,1 --interval-us 34
    uv run 10_planner_timing.py --port <port> --motors 0,1,2,3 --interval-us 100 --steps 8000
    # soak: out-and-back moves for 60 s (short moves keep the planner ramping), with events
    uv run 10_planner_timing.py --port <port> --motors 0,1 --interval-us 50 --steps 800 --seconds 60 --events 3
"""
import argparse
import time
from typing import ClassVar

from harp.device.client import DeviceError
from harp.device.core import RegisterU16
from harp.protocol import RegisterS16

from stepper import (add_interlock_arg, add_port_arg, configure_motor, disable, enable,
                     move_relative, open_stepper, positions, sd, set_interlock, wait_stopped, write)


class T1msMax(RegisterU16):      # longest core_callback_t_1ms, ticks (read clears)
    address: ClassVar[int] = 121


class SlotMax(RegisterU16):      # longest slot, before_exec entry to after_exec exit, ticks (read clears)
    address: ClassVar[int] = 122


class SlotTicks(RegisterU16):    # ticks per 500 us
    address: ClassVar[int] = 123


class LatMax(RegisterU16):       # longest timer event -> before_exec latency, ticks (read clears)
    address: ClassVar[int] = 124


class MarginMin(RegisterU16):    # smallest margin to the deadline, compare slots, ticks (read resets to 0xFFFF)
    address: ClassVar[int] = 125


class MarginOvfMin(RegisterU16):  # the same, overflow (1 s) slots
    address: ClassVar[int] = 126


class Late(RegisterS16):         # slots that ended past their deadline (read clears)
    address: ClassVar[int] = 127


class OvfSlots(RegisterS16):     # overflow slots seen (read clears)
    address: ClassVar[int] = 128


p = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
add_port_arg(p)
add_interlock_arg(p)
p.add_argument("--motors", default="0", help="comma-separated motors moved together")
p.add_argument("--interval-us", type=int, default=100, help="cruise: us between pulses")
p.add_argument("--start-us", type=int, default=2000, help="start/stop: us between pulses")
p.add_argument("--accel", type=int, default=500000, help="steps/s^2")
p.add_argument("--steps", type=int, default=4000)
p.add_argument("--current", type=float, default=0.5)
p.add_argument("--seconds", type=float, default=0, help="soak: repeat out-and-back moves this long")
p.add_argument("--events", type=int, default=0, help="AccumulatedStepsSamplingRate during the run (3 = 100 Hz)")
p.add_argument("--write-reg", choices=["accel", "interval", "legacy", "limit"], default="accel",
               help="what --write-profile writes: Acceleration (+-1, full profile update), StepInterval "
                    "(+-1 us, cruise speed only), StepAccelerationInterval (the value "
                    "that converts to --accel, and +1; deprecated: converted to Acceleration, then a full "
                    "profile update) or MinPosition (same value: travel limits only, no profile)")
p.add_argument("--keep-enabled", action="store_true",
               help="leave the drivers enabled at the end (disabling them forgets the axes' homing)")
p.add_argument("--write-profile", action="store_true",
               help="while moving, keep rewriting each motor's Acceleration (alternating +-1): a full profile "
                    "update per write, in the core's slot without the planner")
args = p.parse_args()

motors = [int(x) for x in args.motors.split(",")]
dev = open_stepper(args.port)
set_interlock(dev, args.interlock)
rd = lambda reg: int(dev.read(reg).payload)
try:
    slot = rd(SlotTicks)
except DeviceError:
    slot = 0
if slot == 0:
    dev.close()
    raise SystemExit("this firmware was not built with -DMOTION_PROFILE_1MS")
US = 500.0 / slot


class Stats:
    def __init__(self):
        self.t1ms = self.slot = self.lat = self.late = self.ovf = 0
        self.margin = self.margin_ovf = None

    def sample(self):
        self.t1ms = max(self.t1ms, rd(T1msMax))
        self.slot = max(self.slot, rd(SlotMax))
        self.lat = max(self.lat, rd(LatMax))
        for name, reg in (("margin", MarginMin), ("margin_ovf", MarginOvfMin)):
            v = rd(reg)
            if v != 0xFFFF:
                cur = getattr(self, name)
                setattr(self, name, v if cur is None else min(cur, v))
        self.late += rd(Late)
        self.ovf += rd(OvfSlots)

    def line(self):
        f = lambda v: "-" if v is None else f"{v * US:.1f} us"
        return (f"callback max {self.t1ms * US:.1f} us, slot max {self.slot * US:.1f} us, entry latency max "
                f"{self.lat * US:.1f} us | min margin: compare slots {f(self.margin)}, 1 s slots {f(self.margin_ovf)} "
                f"({self.ovf} seen), late {self.late}")


for m in motors:
    configure_motor(dev, m, step_interval_us=args.interval_us, start_interval_us=args.start_us,
                    accel_steps_s2=args.accel, current_a=args.current)
mask = sum(1 << m for m in motors)
enable(dev, mask)
time.sleep(0.1)
idle = Stats(); idle.sample()             # clear
time.sleep(1.2)                           # an idle period with at least one 1 s slot
idle = Stats(); idle.sample()
if args.events:
    write(dev, sd.AccumulatedStepsSamplingRate, args.events)

# StepAccelerationInterval that converts to --accel: a = 2e12 dp / (nominal start (start + nominal))
legacy_dp = max(2, min(1999, round(args.accel * args.interval_us * args.start_us
                                   * (args.start_us + args.interval_us) / 2e12)))
p0 = positions(dev)
run = Stats()
accepted = None
moves = 0
writes = 0
t_end = time.monotonic() + args.seconds
sign = 1
while True:
    moving = []
    for m in motors:
        try:
            move_relative(dev, m, sign * args.steps)
            moving.append(m)
        except DeviceError:               # refused by admission control
            pass
    if args.write_profile:
        # poll like wait_stopped, writing an Acceleration register between polls
        last, stable, k = positions(dev), 0, 0
        while stable < 3:
            m = motors[k % len(motors)]
            alt = (k // len(motors)) % 2
            if args.write_reg == "accel":
                write(dev, getattr(sd, f"Motor{m}Acceleration"), args.accel + alt)
            elif args.write_reg == "interval":
                write(dev, getattr(sd, f"Motor{m}StepInterval"), args.interval_us + alt)
            elif args.write_reg == "legacy":
                write(dev, getattr(sd, f"Motor{m}StepAccelerationInterval"), legacy_dp + alt)
            else:
                reg = getattr(sd, f"Motor{m}MinPosition")
                write(dev, reg, int(dev.read(reg).payload))
            k += 1
            time.sleep(0.005)
            cur = positions(dev)
            stable = stable + 1 if cur == last else 0
            last = cur
        writes += k
    else:
        for m in moving:
            wait_stopped(dev, m)
    if accepted is None:
        accepted = moving
        p1 = positions(dev)
    moves += 1
    run.sample()
    sign = -sign
    if sign == 1 and time.monotonic() >= t_end:   # back at the start
        break

if args.events:
    write(dev, sd.AccumulatedStepsSamplingRate, 0)
p_end = positions(dev)
print(f"{len(accepted)}/{len(motors)} motors accepted @{args.interval_us} us, {moves} moves of {args.steps}"
      f"{f', {writes} profile writes' if args.write_profile else ''}:")
print(f"  run:  {run.line()}")
print(f"  idle: {idle.line()}")
print("pulses moved on the first move:", [b - a for a, b in zip(p0, p1)], " net at the end:", [b - a for a, b in zip(p0, p_end)])
if not args.keep_enabled:
    disable(dev, mask)
dev.close()
