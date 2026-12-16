#!/bin/sh
# Build cycles.c + motion.c for a simulated ATmega128 and run it in simavr.
# AVR_GCC: avr-gcc to use (default: from PATH). SIMAVR: simavr command (default:
# simavr; on Windows "wsl.exe -e simavr" with the build dir reachable from WSL).
set -e
cd "$(dirname "$0")"
AVR_GCC=${AVR_GCC:-avr-gcc}
SIMAVR=${SIMAVR:-simavr}
mkdir -p build
"$AVR_GCC" -mmcu=atmega128 -DF_CPU=16000000UL -Os -std=gnu99 -Wall -funsigned-char -funsigned-bitfields \
	-fpack-struct -fshort-enums -mrelax -I. -I../../StepperDriver \
	cycles.c ../../StepperDriver/motion.c -o build/cycles.elf -lm
$SIMAVR -m atmega128 -f 16000000 build/cycles.elf 2>&1 | tr -d '\033' | sed -e 's/\[3[0-9]m//g; s/\[0m//g; s/\.$//' | grep -v '^Loaded'
