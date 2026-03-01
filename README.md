# CHIP-8 Emulator

A CHIP-8 emulator in C# with a MonoGame frontend and a test-driven core.

The emulator defaults to `1800 Hz` CPU pacing with timers fixed at `60 Hz`. CPU rate is configurable because CHIP-8 instruction rate is not standardized across historical interpreters.

## Projects
- `Chip8.Core`: emulator state and opcode execution
- `Chip8.Core.Tests`: unit tests for opcode and VM behavior
- `Chip8.MonoGame`: desktop frontend, rendering, keyboard input, ROM launching
- `apps`: Octo source files for locally authored CHIP-8 ROMs

App development guide:
- [`APP_DEV.md`](/Users/nizmow/Code/Net8/APP_DEV.md)
- [`CHIP8_APP_REFERENCE.md`](/Users/nizmow/Code/Net8/docs/CHIP8_APP_REFERENCE.md)
- Bundled Codex skill: `.codex/skills/chip8-app-dev/`

## Agent Support
- `APP_DEV.md` is the primary getting-started guide for humans and agents.
- `docs/CHIP8_APP_REFERENCE.md` is the compact CHIP-8 authoring reference.
- Codex users can also use the bundled skill in `.codex/skills/chip8-app-dev/`.
- Claude, Gemini, and other agents should use the repo docs directly.

## Status
- Core VM state, framebuffer, timers, stack, keypad state
- MonoGame frontend, headless runner, console debugger, scripted input harness
- MonoGame frontend now emits a basic looping tone while `SoundTimer > 0`
- Implemented opcode groups:
  - `00E0`, `00EE`
  - `1NNN`, `2NNN`
  - `3XNN`, `4XNN`, `5XY0`, `6XNN`, `7XNN`, `8XY0`-`8XY7`, `8XYE`, `9XY0`
  - `ANNN`, `DXYN`
  - `EX9E`, `EXA1`
  - `FX07`, `FX0A`, `FX15`, `FX18`, `FX1E`, `FX33`, `FX55`, `FX65`

## Run
```bash
mise run run
```

This will load the first ROM found in `./roms`. If no ROM is available, it falls back to an inline demo.

## CLI
List ROMs:
```bash
mise run roms
```

Run a specific ROM by filename:
```bash
mise run run -- --rom 2-ibm-logo.ch8
```

Run a specific ROM by path:
```bash
mise run run -- --rom ./roms/6-keypad.ch8
```

Tune CPU pacing for a ROM:
```bash
mise run run -- --rom 6-keypad.ch8 --cpu-hz 1800
```

Headless framebuffer dump after a fixed number of cycles:
```bash
mise run run -- --rom 2-ibm-logo.ch8 --headless --cycles 40 --dump-framebuffer
```

Headless state dump after a fixed number of cycles:
```bash
mise run run -- --rom 3-corax+.ch8 --headless --cycles 1200 --dump-state
```

Optional full memory dump:
```bash
mise run run -- --rom 2-ibm-logo.ch8 --headless --cycles 40 --dump-memory
```

Headless frame-based run with scripted input:
```bash
mise run run -- --rom 6-keypad.ch8 --headless --frames 120 --script scripts/keypad-tap-5.json --dump-framebuffer
```

The integration suite also builds and verifies a locally authored app (`movable_sprite.8o`) via scripted input.

Console debugger:
```bash
mise run run -- --rom 6-keypad.ch8 --debugger
```

Live input trace for GUI debugging:
```bash
mise run run -- --rom 6-keypad.ch8 --cpu-hz 1800 --trace-input
```

## Controls
CHIP-8 keypad is mapped like this:

```text
1 2 3 C    ->    1 2 3 4
4 5 6 D    ->    Q W E R
7 8 9 E    ->    A S D F
A 0 B F    ->    Z X C V
```

`Esc` exits.

## Tests
```bash
mise run test
```

Integration suite:
```bash
mise run integ
```

Authored app checks:
```bash
mise run app-check
```

That task is manifest-driven via `apps/apps.json` and implemented in Deno for easier maintenance and agent edits.
It is intended for shared example/regression apps, not every temporary local app.

## ROMs
Drop `.ch8`, `.rom`, or `.bin` files into `./roms`.

Author new CHIP-8 apps in Octo source under `./apps`, then assemble them into `./roms`:
```bash
mise run app-build -- hello
```

For ad hoc app work, run directly from the CLI after building:
```bash
mise run run -- --rom hello.ch8
```

This uses Octo via `mise`-managed `node` and `npm:@chipcode/octo-assembler`.
For app workflow and CHIP-8 authoring notes, use:
- [`APP_DEV.md`](/Users/nizmow/Code/Net8/APP_DEV.md) for workflow
- [`CHIP8_APP_REFERENCE.md`](/Users/nizmow/Code/Net8/docs/CHIP8_APP_REFERENCE.md) for VM/input/opcode reference

Fetch the Timendus test ROMs automatically:
```bash
mise run fetch-roms
```

## Common Tasks
```bash
mise run build
mise run app-build -- hello
mise run app-check
mise run fetch-roms
mise run integ
mise run test
mise run roms
mise run run
```
