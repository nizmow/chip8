# Agentic Harness Plan

## Goal
Build a scriptable, inspectable harness around the emulator so an agent can drive interactive software deterministically without relying on manual GUI observation.

## Core Principle
Treat the emulator as a controllable test environment, not just a windowed app.

The agent should be able to:
- load a target
- inject inputs
- run for deterministic cycle/frame counts
- inspect internal and external state
- assert on outcomes
- replay failures

## Why This Matters
Purely interactive workflows do not scale for agentic coding.

The hard problems are:
- timing is hard to reason about by eye
- screenshots alone are too ambiguous
- manual input is not reproducible
- regressions are difficult to localize

The solution is to build machine-friendly control and observation surfaces.

## Proposed Architecture

### 1. Headless Execution
Run the emulator without opening a window.

Capabilities:
- load ROM/app
- reset state
- execute fixed cycles
- execute fixed frames
- stop on explicit triggers

Why:
- deterministic
- CI/test friendly
- fast iteration

### 2. Input Scripting
Drive execution with declarative input scripts instead of real-time keyboard interaction.

Possible formats:

Simple frame events:
```json
[
  { "frame": 10, "key": "5", "action": "down" },
  { "frame": 20, "key": "5", "action": "up" }
]
```

Higher-level scripting:
```json
[
  { "frames": 30 },
  { "press": "5", "for_frames": 8 },
  { "frames": 60 }
]
```

Why:
- reproducible
- readable
- easy for an agent to generate

### 3. Observable State Outputs
Expose multiple levels of output, not just screenshots.

Useful outputs:
- framebuffer dump
- memory dump
- register dump
- timers
- stack state
- program counter / `I`
- opcode trace
- optional PNG screenshot

Why:
- state dumps are diffable and scriptable
- screenshots are useful but not sufficient

### 4. Save States / Snapshots
Allow the emulator to serialize and restore full VM state.

Include:
- memory
- registers
- stack / stack pointer
- timers
- framebuffer
- key state
- program counter / `I`
- quirk mode configuration

Why:
- fast reproduction
- faster debugging loops
- easy branching from interesting states

### 5. Scenario Runner
Build a runner for named scenarios that combine ROM loading, input scripts, runtime limits, and assertions.

Examples:
- `scenario keypad-basic-navigation`
- `scenario title-screen-to-start`
- `scenario draw-logo-and-halt`

A scenario should define:
- target ROM/app
- input script
- runtime bounds
- assertions
- artifact outputs

### 6. Assertions
Prefer semantic assertions over screenshot-only checking.

Examples:
- framebuffer changed
- framebuffer stabilized
- register `VF == 1`
- `PC` reached expected address
- timer became non-zero
- key press changed state
- region contains non-empty pixels
- state hash matches expected checkpoint

For more advanced targets later:
- OCR on framebuffer
- cursor detection
- HUD/text extraction
- region-based visual comparisons

### 7. Failure Artifacts
Every failure should emit enough information for replay and diagnosis.

Artifacts:
- ROM/app path
- config / quirks mode
- input script
- cycle/frame count
- final state dump
- framebuffer dump
- optional screenshot
- trace tail

Why:
- reproducible failures
- easier agent iteration

## Test Pyramid For Interactive Targets

### Layer 1: Unit Tests
- opcode behavior
- state transitions
- edge-case semantics

### Layer 2: Scenario Tests
- scripted input
- deterministic stepping
- state assertions

### Layer 3: Visual Smoke Tests
- framebuffer snapshots
- optional images

### Layer 4: Manual Interactive Runs
- final sanity checks
- exploratory debugging

The agent should primarily operate in layers 1 through 3.

## Recommended Phased Plan

### Phase 1: Deterministic Control Surface
- add headless stepping commands
- add state dumps:
  - framebuffer
  - registers
  - timers
  - stack
  - memory slices
- add trace mode

### Phase 2: Input Scripts
- define input script format
- apply key presses/releases at frame or cycle boundaries
- support fixed runtime limits

### Phase 3: Scenario Runner
- named scenario files
- assertions
- artifact capture
- pass/fail summaries

### Phase 4: Save States
- snapshot format
- save/load commands
- replay from interesting states

### Phase 5: Higher-Level Visual/Semantic Probes
- framebuffer region checks
- optional OCR/text extraction
- UI-state-style probes for more complex apps

## Suggested Initial CLI Surface

Examples:
```bash
chip8 --headless --rom roms/6-keypad.ch8 --cycles 500 --dump-framebuffer
chip8 --headless --rom roms/6-keypad.ch8 --script scripts/keypad-basic.json
chip8 --headless --rom roms/2-ibm-logo.ch8 --until-stable 10 --dump-framebuffer
chip8 --headless --rom roms/6-keypad.ch8 --trace
chip8 --headless --rom roms/6-keypad.ch8 --save-state out/state.json
chip8 --headless --load-state out/state.json --script scripts/continue.json
```

## Near-Term Recommendation
After the emulator is functionally complete:

1. add `--dump-state`
2. add `--trace`
3. add input scripting
4. add scenario files + runner
5. add save-state support

This sequence gives the best leverage early without overbuilding.
