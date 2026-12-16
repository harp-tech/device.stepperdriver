# Harp StepperDriver firmware

Firmware for the Harp Stepper Driver (ATxmega128A1U, four TMC2210 step/dir drivers).
The Microchip Studio project is `StepperDriver/StepperDriver.cproj`. This README covers
the command-line workflow with `make`, which builds the Harp-named release files for both
board revisions. It works on Windows (Git Bash), macOS and Linux.

## One-time setup (Windows)

1. Install [Git for Windows](https://gitforwindows.org/). Run every command below in **Git Bash**.
2. Install the AVR compiler. Either:
   - install [Microchip Studio](https://www.microchip.com/en-us/tools-resources/develop/microchip-studio),
     which ships the Microchip AVR 8-bit toolchain 3.6.2 (GCC 5.4) and a `make`, or
   - download the [Microchip AVR 8-bit toolchain](https://www.microchip.com/en-us/tools-resources/develop/microchip-studio/gcc-compilers)
     for Windows on its own and install GNU Make (`winget install ezwinports.make`).
3. Put the toolchain's `bin` folder on `PATH`, plus Microchip Studio's `shellutils` folder if
   that is where `make` comes from. With a default Microchip Studio install, add to `~/.bashrc`:

   ```sh
   export PATH="/c/Program Files (x86)/Atmel/Studio/7.0/toolchain/avr8/avr8-gnu-toolchain/bin:/c/Program Files (x86)/Atmel/Studio/7.0/shellutils:$PATH"
   ```

   `avr-gcc --version` and `make --version` should then both work in a new Git Bash window.
4. Install the [.NET SDK](https://dotnet.microsoft.com/download), then the flashing tool:

   ```sh
   dotnet tool install -g Harp.Toolkit            # flashes .hex files over the USB serial port
   dotnet tool install -g dotnet-t4               # only needed to regenerate the Bonsai interface
   ```

5. For the Python hardware tests, install [uv](https://docs.astral.sh/uv/): `winget install astral-sh.uv`.

The Makefile uses `avr-gcc` from `PATH`. To pick another compiler: `make AVR_BIN=/path/to/bin`.

### macOS and Linux

```sh
brew install avr-gcc@15 avr-binutils uv       # macOS; avr-gcc@15 is keg-only, and the Makefile finds it anyway
dotnet tool install -g Harp.Toolkit
dotnet tool install -g dotnet-t4               # only needed to regenerate the Bonsai interface
export PATH="$HOME/.dotnet/tools:$PATH"        # add to ~/.zshrc so harp.toolkit is found
```

On macOS the Makefile uses Homebrew's `/opt/homebrew/opt/avr-gcc@15/bin` when it exists,
and otherwise `avr-gcc` from `PATH`. On Linux, install avr-gcc and avr-binutils from your
distribution or another build and put them on `PATH`.

## Build

```sh
cd Firmware/StepperDriver
make            # -> build/StepperDriver.hex plus the Harp-named release copy
                #    build/StepperDriver-fw1.0-harp1.15-hw1.0-ass0.hex
make HW=1.1     # same, for the revision 1.1 boards (enable-line/USB-C protection); the
                # device then reports hardware 1.1 and the file is named ...-hw1.1-...
make clean
```

The last line of the build reports SRAM. The chip has 8 KB; the Harp core library's
UART buffer uses most of it, so the build fails on purpose if less than 300 bytes are
left for the stack.

## Flash (Harp Toolkit over USB; no programmer needed)

1. Connect the board over USB and power it.
2. Find its serial port: on Windows a COM port, listed in Device Manager under
   "Ports (COM & LPT)"; on macOS `ls /dev/tty.usbserial-*`. `harp.toolkit list` prints the
   serial ports it can see.
3. `make flash PORT=COM5` (macOS: `make flash PORT=/dev/tty.usbserial-XXXX`).
   This runs `harp.toolkit update build/StepperDriver-fw<...>.hex --port <port>` with
   `DOTNET_ROLL_FORWARD=Major`, because the toolkit targets .NET 8 and newer SDKs only
   ship their own runtime.
4. Power-cycle the board. Reading its WhoAmI should return 1130 and the firmware
   version printed in `app.c`.

If Harp Toolkit stops at 30 % with "did not respond with a bootloader message", flash with
`tests/hw/flash.py` instead (see `tests/hw/README.md`).

If a board has never had the Harp bootloader, the 2x3 header `PDI1` on the PCB accepts an
Atmel-ICE / AVRISP mkII in PDI mode:
`avrdude -c atmelice_pdi -p x128a1u -U application:w:build/StepperDriver.hex:i`
(`application:` writes only the application section and leaves a bootloader intact).

## Motion engine (firmware 1.0)

Every move is a trapezoid: `Motor{n}MaximumStepInterval` sets the start/stop speed,
`Motor{n}StepInterval` the cruise speed and `Motor{n}Acceleration` (steps/s², new in 1.0)
the ramp. The old `Motor{n}StepAccelerationInterval` register still works and is converted
to an equivalent acceleration, written to `Motor{n}Acceleration` about 0.5 ms after the write. `StepRelative` (constant-speed jog) and the Quick* registers
use the same engine. Things worth knowing:

- Stops (end of move, `StopMotors`, inputs, emergency) take effect at the next pulse, so
  the pulse count is always exact; at the slowest configured speed that is up to 16 ms.
- A move, jog or homing request is refused (error reply) if it would overload the CPU.
  The Harp core runs its callbacks in a timer interrupt with a 480-512 µs deadline per
  slot, and overrunning it hangs the device; the 1 ms planner runs there (~30 µs per
  ramping motor), stretched by the step interrupts (~2.6 µs per pulse) of all moving
  motors. So the more motors move, the lower the pulse rate they may share, and the
  fastest motor's pulse interrupt must never wait longer than its period. Fastest
  admitted speeds: one or two motors at 10 µs between pulses, three at 17 µs, four at
  29 µs; while an axis homes (each leg start or end changes a profile in that slot),
  one at 10 µs, two at 15 µs, three at 30 µs, four at 66 µs. On the board, at each non-homing
  limit with events, the tightest slot ends at least 140 µs before its deadline; with
  profile writes during the moves too, at least 84 µs (two motors at 10 µs; the step
  interrupts then take half the CPU); with axes homing over and over next to motors at the
  fastest speed admitted, at least 67 µs. The model and its constants are in `StepperDriver/motion.h`; slot timing is
  measured on the board with `tests/hw/10_planner_timing.py` (needs a
  `-DMOTION_PROFILE_1MS` build) and planner cycles in simavr with `tests/cycles/run.sh`.
- Encoder and AccumulatedSteps events are sent in the core's slots that do not run the
  planner, which keeps them out of the busiest slot.
- Motors started by one write to an array register (`MoveRelative`, `MoveAbsolute`,
  `TriggerQuickMovement`) are admitted together: the write is refused if they would not
  fit side by side (previously each was only checked against the motors already
  moving).
- A speed write (`Motor{n}StepInterval` / `MaximumStepInterval`) to a moving motor is
  refused if the motor would no longer fit at the new speed.
- Speed-profile writes and Quick moves take effect about 5 ms later: the profile is
  recomputed in small steps across the next command slots, so a write never overruns a
  slot next to fast motors. A move requested in the meantime waits for the new profile;
  the Quick registers of a motor refuse writes until its triggered Quick move has its
  profile.
- Travel limits (`Motor{n}MaxPosition` / `MinPosition`) clamp the target, so a move
  decelerates into the limit instead of stopping abruptly.
- Step intervals range from 10 to 16000 µs (0.9 allowed 100 to 20000). The pulse timer
  counts in 0.25 µs to keep fast speeds accurate, and its 16-bit period ends at 16.38 ms;
  writes above 16000 are refused.
- The engine is `StepperDriver/motion.c` (no AVR code) + `stepper_control.c` (timers,
  interrupts). The architecture is summarized at the top of `StepperDriver/motion.h`.

## Homing (firmware 1.0)

Set the per-motor arrays once, then write a motor mask to `HomeMotors`:

| Register | Address | Per motor | Default |
|---|---|---|---|
| `HomeMotors` | 145 | mask of motors to home | |
| `HomingState` | 146 | event: homed (bits 0-3), homing (bits 4-7) | |
| `HomingConfig` | 147 | input (bits 0-1), endstop at the positive end (0x10), active low (0x20) | input n, negative end, active high |
| `HomingStepInterval` | 148 | µs between pulses, search and backoff | 100 |
| `HomingSlowStepInterval` | 149 | µs between pulses, final approach | 500 |
| `HomingSearchDistance` | 150 | maximum pulses searched | 0 (refuses homing until set) |
| `HomingBackoff` | 151 | pulses backed off before the final approach | 800 |

Each motor homes on its own: move off the sensor if it is already triggered, search fast,
back off, approach slowly; the sensor edge (caught in the input interrupt, the motor stops
at the next pulse) becomes position 0. Writing `HomeMotors` again while some motors are
homing starts the new ones and leaves the others alone. A motor that is moving is stopped
first. While homing, a motor ignores its travel limits (the registers are not changed),
refuses moves, is not stopped by `Input{n}OpMode`, and sends no `MotorStopped` events
(`DisableDigitalInputs` is refused for an endstop input in use);
`HomingState` reports the result. `StopMotors` cancels homing; disabling the driver, a
driver error or the emergency input clear the homed bit.

Failure mode to know about: an unplugged input reads low, which an active-high endstop
reports as "not triggered". Homing then searches the whole `HomingSearchDistance` and
pushes against the hard stop for the part beyond the travel (seen on the bench: ~27 mm
of stalling at 12.5 mm/s, 0.5 A). Keep the search distance only a little above the
travel (32 mm for the 30 mm stages) and the current low. An active-low sensor would fail
safe instead: unplugged it reads "triggered", and homing gives up after moving
4 x `HomingBackoff` away from the endstop. The logic is
`StepperDriver/homing.c` (no AVR code, covered by `make test`).

## Tests

Run these from the `Firmware` folder.

```sh
make -C tests test     # host-side unit tests of the motion engine, admission and homing
tests/cycles/run.sh    # planner CPU cycles per tick, in simavr (needs avr-gcc and simavr)
```

The host tests build with gcc or clang and AddressSanitizer, which MinGW gcc does not
support, so on Windows run `make -C tests test` in
[WSL](https://learn.microsoft.com/windows/wsl/install) (Ubuntu: `sudo apt install gcc make`).
`tests/cycles/run.sh` also needs simavr, which on Windows runs in WSL as well:
`SIMAVR="wsl.exe -e simavr" tests/cycles/run.sh`.

`StepperDriver/motion_tables.h` (lookup tables of the planner's fast period and square
root) is generated: `uv run StepperDriver/gen_motion_tables.py > StepperDriver/motion_tables.h`;
`make -C tests test` checks every entry.

Hardware test scripts live in `tests/hw/` and run with uv, which installs the `harp`
package (https://github.com/harp-tech/python) on first use:

```sh
cd tests/hw && uv run 01_identify.py --port COM5
```

## Regenerating the Bonsai interface after a `device.yml` change

From the `Firmware` folder:

```sh
dotnet build ../Generators/Generators.csproj
```
