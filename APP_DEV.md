# CHIP-8 App Development

This guide is for humans or agents building CHIP-8 apps in this repo.

For CHIP-8 VM details, input semantics, and supported opcode notes, use [`docs/CHIP8_APP_REFERENCE.md`](/Users/nizmow/Code/Net8/docs/CHIP8_APP_REFERENCE.md).

## What To Use

- Write app source in `apps/*.8o`
- Assemble with Octo via `mise`
- Run the built ROM with the existing emulator CLI
- Only use `apps/apps.json` if an app should become a shared checked example

## Fast Path

Create or edit an app:

```bash
mise run app-build -- my_app
mise run run -- --rom my_app.ch8
```

For quick inspection:

```bash
mise run run -- --rom my_app.ch8 --headless --cycles 40 --dump-framebuffer
mise run run -- --rom my_app.ch8 --headless --frames 60 --script scripts/my-app.json --dump-framebuffer
```

## Example Sources

Use one of these as a starting point:

- `apps/hello.8o`
  - static draw example
- `apps/movable_sprite.8o`
  - level-based keypad polling with `EX9E`
- `apps/menu_wait_key.8o`
  - blocking key wait with `FX0A`

## Controls

This emulator maps CHIP-8 keys like this:

```text
1 2 3 C    ->    1 2 3 4
4 5 6 D    ->    Q W E R
7 8 9 E    ->    A S D F
A 0 B F    ->    Z X C V
```

Example:
- keyboard `Q` means CHIP-8 key `4`
- keyboard `D` means CHIP-8 key `9`
- keyboard `1` means CHIP-8 key `1`

Scripted input files use CHIP-8 key values, not host keyboard letters.

## Typical Workflow

1. Copy an example source from `apps/`
2. Edit the `.8o` file
3. Build it with `mise run app-build -- <name>`
4. Run it with `mise run run -- --rom <name>.ch8`
5. If needed, debug with:

```bash
mise run run -- --rom <name>.ch8 --debugger
mise run run -- --rom <name>.ch8 --trace-input
```

## Shared Example Workflow

Most apps should stay CLI-only.

Only add an app to `apps/apps.json` if it should become a maintained shared example or regression target.

If you do that, also add:

1. a scripted input file in `scripts/`
2. an expected framebuffer fixture in `fixtures/`

Then verify with:

```bash
mise run app-check
```

## Current Tooling

- `mise run app-build -- <name>`
  - assemble `apps/<name>.8o` into `roms/<name>.ch8`
- `mise run run -- --rom <name>.ch8`
  - run the ROM in the MonoGame frontend
- `mise run app-check`
  - build and verify only the shared app examples listed in `apps/apps.json`
- `mise run integ`
  - emulator regression suite

## Notes

- CPU pacing defaults to `1800 Hz`
- timers stay fixed at `60 Hz`
- use `--cpu-hz <n>` only if a specific ROM/app needs different pacing
- `app-check` is optional; it is not required for every temporary app
