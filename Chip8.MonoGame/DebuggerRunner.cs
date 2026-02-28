using System;
using Chip8.Core;

namespace Chip8.MonoGame;

internal static class DebuggerRunner
{
    public static int Run(string? romPath, LauncherOptions options)
    {
        var cyclesPerFrame = Math.Max(1, (int)Math.Round(options.CpuHz / LauncherOptions.TimerHz));
        var cpu = new Chip8Cpu();
        var activeKeys = new bool[Chip8State.KeyCount];
        var romName = RomBootstrap.LoadStartupRom(cpu, romPath);
        var halted = false;

        Console.WriteLine($"Loaded ROM: {romName} (CPU {options.CpuHz:0} Hz)");
        Console.WriteLine("Debugger mode. Type 'help' for commands.");

        while (true)
        {
            Console.Write("chip8> ");
            var line = Console.ReadLine();
            if (line is null)
            {
                Console.WriteLine();
                return 0;
            }

            var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (parts.Length == 0)
            {
                continue;
            }

            var command = parts[0].ToLowerInvariant();
            try
            {
                switch (command)
                {
                    case "h":
                    case "help":
                        PrintHelp();
                        break;

                    case "q":
                    case "quit":
                    case "exit":
                        return 0;

                    case "state":
                    case "regs":
                        Console.WriteLine(DebugDumpFormatter.FormatState(cpu.State));
                        break;

                    case "fb":
                    case "framebuffer":
                        Console.WriteLine(DebugDumpFormatter.FormatFramebuffer(cpu.State));
                        break;

                    case "mem":
                    {
                        var start = parts.Length > 1 ? ParseNumber(parts[1]) : 0;
                        var length = parts.Length > 2 ? ParseNumber(parts[2]) : 256;
                        Console.WriteLine(DebugDumpFormatter.FormatMemory(cpu.State, start, length));
                        break;
                    }

                    case "press":
                    case "keydown":
                    {
                        var key = ParseChipKey(parts);
                        activeKeys[key] = true;
                        cpu.State.PendingKeyPress = (byte)key;
                        SyncKeys(cpu, activeKeys);
                        Console.WriteLine($"Key {key:X1} down");
                        break;
                    }

                    case "release":
                    case "keyup":
                    {
                        var key = ParseChipKey(parts);
                        activeKeys[key] = false;
                        SyncKeys(cpu, activeKeys);
                        Console.WriteLine($"Key {key:X1} up");
                        break;
                    }

                    case "step":
                    {
                        var cycles = parts.Length > 1 ? ParseNumber(parts[1]) : 1;
                        halted = RunCycles(cpu, activeKeys, cycles, halted);
                        Console.WriteLine(DebugDumpFormatter.FormatState(cpu.State));
                        break;
                    }

                    case "frame":
                    case "frames":
                    {
                        var frames = parts.Length > 1 ? ParseNumber(parts[1]) : 1;
                        halted = RunFrames(cpu, activeKeys, frames, halted, cyclesPerFrame);
                        Console.WriteLine(DebugDumpFormatter.FormatState(cpu.State));
                        break;
                    }

                    case "reset":
                        romName = RomBootstrap.LoadStartupRom(cpu, romPath);
                        Array.Clear(activeKeys);
                        halted = false;
                        Console.WriteLine($"Reset ROM: {romName}");
                        Console.WriteLine(DebugDumpFormatter.FormatState(cpu.State));
                        break;

                    default:
                        Console.WriteLine($"Unknown command: {parts[0]}");
                        break;
                }
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }

    private static bool RunCycles(Chip8Cpu cpu, bool[] activeKeys, int cycles, bool halted)
    {
        if (halted)
        {
            Console.WriteLine("Execution halted. Use 'reset' to restart.");
            return true;
        }

        SyncKeys(cpu, activeKeys);
        for (var i = 0; i < cycles; i++)
        {
            if (cpu.State.IsWaitingForKey && cpu.State.PendingKeyPress is null)
            {
                break;
            }

            try
            {
                cpu.Step();
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
                return true;
            }
        }

        return false;
    }

    private static bool RunFrames(Chip8Cpu cpu, bool[] activeKeys, int frames, bool halted, int cyclesPerFrame)
    {
        if (halted)
        {
            Console.WriteLine("Execution halted. Use 'reset' to restart.");
            return true;
        }

        for (var frame = 0; frame < frames; frame++)
        {
            SyncKeys(cpu, activeKeys);
            for (var i = 0; i < cyclesPerFrame; i++)
            {
                if (cpu.State.IsWaitingForKey && cpu.State.PendingKeyPress is null)
                {
                    break;
                }

                try
                {
                    cpu.Step();
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine(ex.Message);
                    return true;
                }
            }

            cpu.TickTimers();
        }

        return false;
    }

    private static void SyncKeys(Chip8Cpu cpu, bool[] activeKeys)
    {
        Array.Copy(activeKeys, cpu.State.Keys, Chip8State.KeyCount);
    }

    private static int ParseChipKey(string[] parts)
    {
        if (parts.Length < 2)
        {
            throw new ArgumentException("Missing key value.");
        }

        return InputScript.ParseChipKey(parts[1]) ??
            throw new ArgumentException($"Invalid CHIP-8 key: {parts[1]}");
    }

    private static int ParseNumber(string value)
    {
        if (value.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
        {
            return Convert.ToInt32(value[2..], 16);
        }

        return int.Parse(value);
    }

    private static void PrintHelp()
    {
        Console.WriteLine("Commands:");
        Console.WriteLine("  help                 Show this help");
        Console.WriteLine("  state | regs         Show PC/I/SP/timers/registers");
        Console.WriteLine("  fb                   Dump framebuffer");
        Console.WriteLine("  mem [addr] [len]     Dump memory (defaults: 0, 256)");
        Console.WriteLine("  press <hexkey>       Set key down and latch a press");
        Console.WriteLine("  release <hexkey>     Release key");
        Console.WriteLine("  step [n]             Execute n CPU cycles");
        Console.WriteLine("  frame [n]            Execute n frames (CPU cycles derived from --cpu-hz, plus timer tick)");
        Console.WriteLine("  reset                Reload current ROM");
        Console.WriteLine("  quit                 Exit debugger");
    }
}
