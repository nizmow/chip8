using System;
using System.IO;
using Chip8.Core;

namespace Chip8.MonoGame;

internal static class RomBootstrap
{
    public static string LoadStartupRom(Chip8Cpu cpu, string? romPath)
    {
        if (romPath is not null)
        {
            var romBytes = File.ReadAllBytes(romPath);
            cpu.Reset();
            cpu.LoadRom(romBytes);
            return Path.GetFileName(romPath);
        }

        LoadInlineDemoRom(cpu);
        return "inline demo";
    }

    private static void LoadInlineDemoRom(Chip8Cpu cpu)
    {
        // Clear screen, set I, set coordinates, draw 5-row sprite, then idle forever.
        byte[] program =
        [
            0x00, 0xE0,
            0xA3, 0x00,
            0x60, 0x08,
            0x61, 0x06,
            0xD0, 0x15,
            0x12, 0x0A
        ];

        cpu.Reset();
        cpu.LoadRom(program);

        // A simple "0" glyph at I=0x300.
        cpu.State.Memory[0x300] = 0xF0;
        cpu.State.Memory[0x301] = 0x90;
        cpu.State.Memory[0x302] = 0x90;
        cpu.State.Memory[0x303] = 0x90;
        cpu.State.Memory[0x304] = 0xF0;
    }
}
