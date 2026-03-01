# CHIP-8 App Reference

Compact repo-specific reference for writing CHIP-8 apps against this emulator.
Use [`APP_DEV.md`](/Users/nizmow/Code/Net8/APP_DEV.md) for workflow; use this file for VM behavior and authoring constraints.

## VM Basics

- Display: `64x32`
- Program start: `0x200`
- Timers: `60 Hz`
- Default CPU pacing in this repo: `1800 Hz`
- CPU pacing is configurable with `--cpu-hz <n>`

## Input

CHIP-8 keypad:

```text
1 2 3 C
4 5 6 D
7 8 9 E
A 0 B F
```

Host keyboard mapping in this emulator:

```text
1 2 3 4
Q W E R
A S D F
Z X C V
```

Examples:
- keyboard `Q` => CHIP-8 key `4`
- keyboard `D` => CHIP-8 key `9`
- keyboard `1` => CHIP-8 key `1`

Scripted input files use CHIP-8 key values, not host keyboard letters.

## Input Opcodes

Use `EX9E` / `EXA1` for level-based polling:
- good for movement and held-key behavior
- see `apps/movable_sprite.8o`

Use `FX0A` for blocking wait-for-key:
- good for menus, prompts, and discrete selections
- see `apps/menu_wait_key.8o`

## Drawing

- `DXYN` draws 8-pixel-wide sprites from memory at `I`
- height is `N` rows
- draw mode is XOR
- `VF` is set on collision
- this emulator wraps drawing on both axes

## Useful Supported Opcodes For App Authors

Control flow:
- `1NNN`, `2NNN`, `00EE`
- `3XNN`, `4XNN`, `5XY0`, `9XY0`

Registers/math:
- `6XNN`, `7XNN`
- `8XY0` to `8XY7`
- `8XYE`

Display/input:
- `00E0`
- `DXYN`
- `EX9E`, `EXA1`
- `FX0A`

Timers/index/storage:
- `ANNN`
- `FX07`, `FX15`, `FX18`, `FX1E`
- `FX33`, `FX55`, `FX65`

## Octo Patterns

Main label:
```text
: main
```

Wait for key:
```text
v0 := key
```

Poll for a key:
```text
v0 := 0x4
if v0 key then ...
```

Draw a sprite:
```text
i := player
sprite v1 v2 8
```

Use delay timer for a simple fixed-step loop:
```text
loop
  vf := delay
  if vf != 0 then
again
vf := 2
delay := vf
```

## Repo Boundaries

- `APP_DEV.md` owns build/run/debug workflow
- This file owns CHIP-8 authoring facts and repo-specific runtime behavior
- `apps/apps.json` is only for maintained shared examples, not normal local app work
