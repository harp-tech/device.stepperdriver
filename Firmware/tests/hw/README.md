# Hardware tests

Python scripts that drive a connected StepperDriver through its USB serial port.
They need [uv](https://docs.astral.sh/uv/) (Windows: `winget install astral-sh.uv`; macOS:
`brew install uv`); each script declares its
dependencies (`harp`, `pyserial`) inline, so `uv run` creates the environment on first use.

On Windows pass the board's COM port to every script (`--port COM5`; Device Manager lists it
under "Ports (COM & LPT)"). On macOS and Linux the scripts use the first
`/dev/tty.usbserial-*` or `/dev/ttyUSB*` when `--port` is left out. The examples below
leave it out.

```sh
cd Firmware/tests/hw
uv run 01_identify.py --port COM5  # macOS/Linux: --port can be left out
uv run 02_move_and_check.py --motor 1 --steps 4000
uv run 02_move_and_check.py --motor 1 --steps 12000 --speed-us 12.5 --accel 2000000   # 15 mm at 100 mm/s
uv run 03_log_profile.py --motor 1 --out profile.csv
uv run 04_limits_and_stop.py --motor 1
uv run 07_home_move_timed.py --motor 0           # home, 15 mm out and back at 100 mm/s, timed, endstop drift check
uv run 08_home_firmware.py --motors 0,1 --search 26000 --late 1   # firmware homing (HomeMotors), zero check
uv run 09_issue_checks.py --motors 0,1       # upstream #31 (MotorStopped on input stop), #34 (quick pulse distance), 16000 us range
uv run 11_home_rig.py                         # home all axes, set travel limits, park at 3 mm (drivers stay on; --disable when done)
uv run 10_planner_timing.py --motors 0,1,2,3 --interval-us 50 --steps 6000 --accel 100000 --seconds 60 --events 3 --write-profile --keep-enabled   # margin to the core slot deadlines (home first: 11_home_rig.py); needs a -DMOTION_PROFILE_1MS build

# If `make flash` (Harp Toolkit) stops at 30 % with "did not respond with a bootloader
# message", find out what the board does after a reset, then flash with the same protocol.
# It also resends a page whose echo is lost, which happens on Windows:
uv run flash.py --probe
uv run flash.py ../../StepperDriver/build/StepperDriver-fw1.0-harp1.15-hw1.0-ass0.hex
```

Register classes come straight from `device.yml` (via `harp.device.schema`), so the
scripts follow the register names in that file (`Motor1StepInterval`,
`Motor1Acceleration`, `AccumulatedSteps`, ...). Keep the motor free to move and start
with a low current (`--current 0.5`).
