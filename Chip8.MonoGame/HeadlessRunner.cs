using System;
using System.Text;
using Chip8.Core;

namespace Chip8.MonoGame;

internal static class HeadlessRunner
{
    public static int Run(string? romPath, LauncherOptions options)
    {
        var cpu = new Chip8Cpu();
        var romName = RomBootstrap.LoadStartupRom(cpu, romPath);
        var cycles = options.Cycles ?? 100;

        Console.WriteLine($"Loaded ROM: {romName}");
        Console.WriteLine($"Running headless for {cycles} cycle(s)");

        for (var i = 0; i < cycles; i++)
        {
            try
            {
                cpu.Step();
            }
            catch (InvalidOperationException ex)
            {
                Console.Error.WriteLine(ex.Message);
                return 1;
            }
        }

        if (options.DumpFramebuffer)
        {
            Console.WriteLine();
            Console.WriteLine("Framebuffer:");
            Console.WriteLine(FormatFramebuffer(cpu.State));
        }

        if (options.DumpMemory)
        {
            Console.WriteLine();
            Console.WriteLine("Memory:");
            Console.WriteLine(FormatMemory(cpu.State));
        }

        return 0;
    }

    private static string FormatFramebuffer(Chip8State state)
    {
        var builder = new StringBuilder();
        for (var y = 0; y < Chip8State.DisplayHeight; y++)
        {
            for (var x = 0; x < Chip8State.DisplayWidth; x++)
            {
                var index = (y * Chip8State.DisplayWidth) + x;
                builder.Append(state.FrameBuffer[index] ? '#' : '.');
            }

            if (y < Chip8State.DisplayHeight - 1)
            {
                builder.AppendLine();
            }
        }

        return builder.ToString();
    }

    private static string FormatMemory(Chip8State state)
    {
        var builder = new StringBuilder();
        for (var address = 0; address < Chip8State.MemorySize; address += 16)
        {
            builder.Append(address.ToString("X3"));
            builder.Append(": ");

            for (var offset = 0; offset < 16; offset++)
            {
                if (offset > 0)
                {
                    builder.Append(' ');
                }

                builder.Append(state.Memory[address + offset].ToString("X2"));
            }

            if (address < Chip8State.MemorySize - 16)
            {
                builder.AppendLine();
            }
        }

        return builder.ToString();
    }
}
