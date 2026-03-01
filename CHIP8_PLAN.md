# CHIP-8 Emulator Plan

## Goal

Get a minimal but usable CHIP-8 emulator running in `Chip8.MonoGame`, with a TDD-first core in `Chip8.Core` that we can extend safely.

## Guiding Constraints

These are always-on constraints, not milestone tasks.

- Core target is standard CHIP-8 only (no SCHIP in MVP).
- Display contract is `64x32`, monochrome.
- Input contract is 16-key hex keypad mapped to keyboard.
- Timing contract is CPU cycles plus `60 Hz` delay/sound timers.
- Keep emulator logic in `Chip8.Core`; keep MonoGame as host/render/input layer.
- Use TDD for opcode and state behavior: failing test first, then implementation.

## Milestone 1: Core Skeleton (TDD Foundation)

Deliverable: deterministic CPU/state model that can load ROM bytes and execute fetch/decode skeleton.

Test scaffolding:
- [x] Add `CpuFetchDecodeExecuteTests`.
- [x] Add `MemoryAndRomLoadTests`.
- [x] Add ROM byte loader helper.
- [x] Add deterministic CPU fixture factory.
- [x] Add step helper (`ExecuteNext()` / `ExecuteCycles(n)`).

Core implementation:
- [x] Implement `Chip8State` (V registers, I, PC, SP, stack, memory, timers, keypad, framebuffer).
- [x] Implement `Chip8Cpu` skeleton (`Reset`, `LoadRom`, `Step`).

Initial tests:
- [x] Verify reset state correctness.
- [x] Verify ROM loads at `0x200`.
- [x] Verify fetch increments PC by 2.
- [x] Define and test unknown opcode handling (throw or trap flag).

## Milestone 2: First Visible Output

Deliverable: enough opcodes to draw predictable pixels and render a simple ROM output.

Opcode slice (TDD):
- [x] Implement and test `00E0` (clear screen).
- [x] Implement and test `1NNN` (jump).
- [x] Implement and test `6XNN` (set register).
- [x] Implement and test `7XNN` (add immediate).
- [x] Implement and test `ANNN` (set I).
- [x] Implement and test `DXYN` (draw sprite, including wrap/clipping and VF collision behavior).

Validation:
- [x] Validate draw behavior with known sprite-byte tests.
- [x] Run IBM logo ROM (or equivalent simple ROM) in core loop and verify framebuffer changes.

## Milestone 3: Interactive MVP In MonoGame

Deliverable: app launches, shows CHIP-8 output, and accepts keyboard input.

- [x] Create MonoGame framebuffer renderer for `64x32` with scale.
- [x] Map keyboard keys to CHIP-8 keypad.
- [x] Add ROM loading from `roms/` at startup.
- [x] Run emulation loop: `N` cycles/frame + `60 Hz` timer tick.
- [x] Add basic launcher/CLI UX for ROM selection and listing.
- [x] Add configurable CPU pacing and tune a reasonable default/working range for interactive ROMs.
- [x] Add basic sound output and visual sound indicator for `SoundTimer`.
- [ ] Add minimal app-level smoke coverage if practical.

Runtime notes:
- Current default CPU pacing is `1800 Hz`, with `2400 Hz` working better for the `keypad` ROM during manual testing.
- CHIP-8 timer behavior remains fixed at `60 Hz`; CPU instruction rate is treated as implementation-configurable.
- Keyboard responsiveness appears consistent with other emulators on keypad test ROMs; no further frontend input tuning is required for MVP.

## Milestone 4: Playable Opcode Expansion

Deliverable: enough instruction support for simple interactive/playable ROMs.

Opcode expansion (TDD):
- [x] Implement and test `3XNN`, `4XNN`, `5XY0`, `9XY0`.
- [x] Implement and test `2NNN`, `00EE`.
- [x] Implement and test `8XY0`, `8XY1`, `8XY2`, `8XY3`, `8XY4`.
- [x] Implement and test `8XY5`, `8XY6`, `8XY7`, `8XYE`.
- [x] Implement and test `EX9E`, `EXA1`.
- [x] Implement and test `FX07`, `FX15`, `FX18`, `FX1E`, `FX0A`.
- [x] Implement and test `FX55`, `FX65`.
- [x] Implement and test `FX33`.

Validation:
- [x] Verify test ROMs can execute substantially further as opcode support expands.
- [x] Verify at least one interactive ROM loop works with input and timers.
- [x] Rerun `corax+` after `FX33` and identify the next blocker if any remain.

## Milestone 5: Regression Hardening

Deliverable: safer iteration with reproducible behavior checks.

Regression guardrails:
- [x] Add ROM-based regression harness.
- [x] Execute fixed cycle counts and assert framebuffer snapshots and/or register states.
- [x] Add headless framebuffer dump to stdout.
- [x] Add optional memory dump to stdout.
- [x] Add `mise` tasks and concise project README.
- [x] Keep opcode implementation table-driven to reduce decode bugs.
- [ ] Ensure `dotnet test` remains green as a pre-merge quality gate.
- [x] Replace single-slot `PendingKeyPress` with a small input queue if rapid taps can still be lost in live frontend input.

## MVP Completion Checklist

- [x] App launches and renders CHIP-8 screen in MonoGame.
- [x] Keyboard input works for mapped keys.
- [x] Timers decrement at `60 Hz`.
- [x] At least one ROM renders visible output from a real ROM (`chip8-logo`, `ibm-logo`).
- [x] Core has strong opcode/unit coverage for implemented instructions.

## Current Focus

- [ ] Decide whether to add minimal app-level smoke coverage or explicitly defer it.
- [ ] Keep `1800 Hz` as the default CPU pacing unless later ROM testing shows a stronger reason to change it.
- [ ] Decide whether authored CHIP-8 app tooling and docs should be folded into this plan or tracked separately.

## Deferred / Optional

- App-level smoke coverage is optional and may not justify the maintenance cost yet.
- Further keyboard responsiveness tuning is not a priority for MVP now that behavior matches other emulators closely.
- Agent/app-authoring workflow is now documented in `APP_DEV.md` and `docs/CHIP8_APP_REFERENCE.md`; it can stay outside the emulator milestone plan unless it starts driving emulator changes again.

## Suggested Execution Order

1. [x] Milestone 1
2. [x] Milestone 2
3. [ ] Milestone 3
4. [x] Milestone 4
5. [ ] Milestone 5
