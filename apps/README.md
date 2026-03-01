# CHIP-8 App Sources

Place Octo source files here with the `.8o` extension.

For the normal app workflow, use [`APP_DEV.md`](/Users/nizmow/Code/Net8/APP_DEV.md).
For VM/input/opcode authoring notes, use [`CHIP8_APP_REFERENCE.md`](/Users/nizmow/Code/Net8/docs/CHIP8_APP_REFERENCE.md).

Default workflow for normal app work is CLI-driven:

```bash
mise run app-build -- my_app
mise run run -- --rom my_app.ch8
```

Build an app into `./roms` with:

```bash
mise run app-build -- hello
```

or:

```bash
mise run app-build -- apps/hello.8o
```

This uses the Octo assembler via `mise`.

Included examples:
- `hello.8o`: static "HI" splash test
- `movable_sprite.8o`: simple interactive template using keypad input and a delay-timed main loop
- `menu_wait_key.8o`: minimal `FX0A` / wait-for-key menu example

`apps/apps.json` is only for shared example/regression apps that should be checked automatically.
You do not need to add every local experiment or throwaway app to that manifest.

`mise run app-check` reads that manifest, builds each listed app, runs its scripted scenarios, and checks the expected framebuffer fixtures.
