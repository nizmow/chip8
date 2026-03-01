---
name: chip8-app-dev
description: Build, run, debug, and validate CHIP-8 applications in this repo using Octo source files under apps/, the mise app-build/app-check tasks, and the MonoGame/headless/debugger tooling. Use when creating a new CHIP-8 app, modifying an app in apps/*.8o, adding scripted app scenarios, or debugging app behavior with headless dumps, the debugger, or trace-input.
---

# CHIP-8 App Dev

Use the repo's CLI-first app workflow.

## Start Here

1. Read `APP_DEV.md`.
2. If you need compact technical details while writing app logic, read `references/chip8-app-reference.md`.
3. Only touch `apps/apps.json` if the app should become a maintained shared example checked by `mise run app-check`.

## Workflow

### Create or edit an app

- Write Octo source in `apps/*.8o`.
- Start from an existing example whenever possible:
  - `apps/hello.8o`
  - `apps/movable_sprite.8o`
  - `apps/menu_wait_key.8o`

### Build

```bash
mise run app-build -- <name>
```

This assembles `apps/<name>.8o` into `roms/<name>.ch8`.

### Run

Interactive:

```bash
mise run run -- --rom <name>.ch8
```

Headless framebuffer dump:

```bash
mise run run -- --rom <name>.ch8 --headless --cycles 40 --dump-framebuffer
```

Headless scripted run:

```bash
mise run run -- --rom <name>.ch8 --headless --frames 60 --script scripts/<scenario>.json --dump-framebuffer
```

### Debug

Console debugger:

```bash
mise run run -- --rom <name>.ch8 --debugger
```

Input trace:

```bash
mise run run -- --rom <name>.ch8 --trace-input
```

State dump:

```bash
mise run run -- --rom <name>.ch8 --headless --cycles 60 --dump-state
```

## Shared Example Rule

Default to CLI-only app work.

Only add an app to `apps/apps.json` when all of the following are true:
- the app is a maintained example for future users/agents
- it has at least one scripted scenario in `scripts/`
- it has an expected framebuffer fixture in `fixtures/`

Then verify with:

```bash
mise run app-check
```

## Validation

For normal app work:
- build the app
- run it interactively or headlessly
- use debugger/trace/dumps as needed

For shared examples:
- run `mise run app-check`

Only run `mise run integ` when emulator-level regression coverage matters, not for every app change.
