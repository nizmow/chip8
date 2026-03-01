# CHIP-8 App Sources

Place Octo source files here with the `.8o` extension.

Build an app into `./roms` with:

```bash
mise run app-build -- hello
```

or:

```bash
mise run app-build -- apps/hello.8o
```

This uses the Octo assembler via `mise`:
- `node` managed by `mise`
- `npm:@chipcode/octo-assembler` managed by `mise`

Included examples:
- `hello.8o`: static "HI" splash test
- `movable_sprite.8o`: simple interactive template using keypad input and a delay-timed main loop
- `menu_wait_key.8o`: minimal `FX0A` / wait-for-key menu example
