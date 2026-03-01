# CHIP-8 App Reference

Compact repo-specific reference for app authoring.

## VM Facts

- Display: `64x32`
- Program start: `0x200`
- Timers: `60 Hz`
- Default CPU pacing in this repo: `1800 Hz`
- Use `--cpu-hz <n>` only if needed for a specific app/ROM

## Key Mapping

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

Scripted input files use CHIP-8 key values, not host keyboard letters.

## App Input Styles

Use `EX9E` / `EXA1` for level-based polling:
- movement
- held-key behavior
- example: `apps/movable_sprite.8o`

Use `FX0A` for blocking selection/wait-for-key:
- menus
- prompts
- discrete choices
- example: `apps/menu_wait_key.8o`

## Drawing

- `DXYN` draws 8-pixel-wide sprites from memory at `I`
- height is `N`
- draw mode is XOR
- `VF` is set on collision
- this emulator wraps on both axes

## Useful Supported Opcodes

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

## Useful Octo Patterns

Main label:
```text
: main
```

Wait for key:
```text
v0 := key
```

Poll a key:
```text
v0 := 0x4
if v0 key then ...
```

Draw a sprite:
```text
i := player
sprite v1 v2 8
```

Simple fixed-step loop with delay timer:
```text
loop
  vf := delay
  if vf != 0 then
again
vf := 2
delay := vf
```
