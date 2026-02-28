using System;
using System.Collections.Generic;
using Chip8.Core;

namespace Chip8.MonoGame;

internal static class HeadlessRunner
{
    public static int Run(string? romPath, LauncherOptions options)
    {
        var cpu = new Chip8Cpu();
        var romName = RomBootstrap.LoadStartupRom(cpu, romPath);
        Console.WriteLine($"Loaded ROM: {romName} (CPU {options.CpuHz:0} Hz)");

        if (options.ScriptPath is not null || options.Frames.HasValue)
        {
            var frames = options.Frames ?? 60;
            var script = options.ScriptPath is not null ? InputScript.Load(options.ScriptPath) : Array.Empty<InputEvent>();
            Console.WriteLine($"Running headless for {frames} frame(s)");
            if (options.ScriptPath is not null)
            {
                Console.WriteLine($"Using input script: {options.ScriptPath}");
            }

            if (!RunFrames(cpu, frames, script, options.CpuHz))
            {
                return 1;
            }
        }
        else
        {
            var cycles = options.Cycles ?? 100;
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
        }

        if (options.DumpFramebuffer)
        {
            Console.WriteLine();
            Console.WriteLine("Framebuffer:");
            Console.WriteLine(DebugDumpFormatter.FormatFramebuffer(cpu.State));
        }

        if (options.DumpState)
        {
            Console.WriteLine();
            Console.WriteLine("State:");
            Console.WriteLine(DebugDumpFormatter.FormatState(cpu.State));
        }

        if (options.DumpMemory)
        {
            Console.WriteLine();
            Console.WriteLine("Memory:");
            Console.WriteLine(DebugDumpFormatter.FormatMemory(cpu.State));
        }

        return 0;
    }

    private static bool RunFrames(Chip8Cpu cpu, int frames, IReadOnlyList<InputEvent> script, double cpuHz)
    {
        var cyclesPerFrame = EmulationRuntime.GetCyclesPerTimerTick(cpuHz);
        var activeKeys = new bool[Chip8State.KeyCount];
        var scriptIndex = 0;

        for (var frame = 0; frame < frames; frame++)
        {
            while (scriptIndex < script.Count && script[scriptIndex].Frame == frame)
            {
                var inputEvent = script[scriptIndex];
                var chipKey = InputScript.ParseChipKey(inputEvent.Key);
                if (chipKey is null)
                {
                    Console.Error.WriteLine($"Invalid key in input script: {inputEvent.Key}");
                    return false;
                }

                if (string.Equals(inputEvent.Action, "down", StringComparison.OrdinalIgnoreCase))
                {
                    activeKeys[chipKey.Value] = true;
                    cpu.State.EnqueuePendingKeyPress(chipKey.Value);
                }
                else
                {
                    activeKeys[chipKey.Value] = false;
                }

                scriptIndex++;
            }

            Array.Copy(activeKeys, cpu.State.Keys, Chip8State.KeyCount);

            for (var i = 0; i < cyclesPerFrame; i++)
            {
                if (EmulationRuntime.IsBlockedOnKeyWait(cpu))
                {
                    break;
                }

                try
                {
                    cpu.Step();
                }
                catch (InvalidOperationException ex)
                {
                    Console.Error.WriteLine(ex.Message);
                    return false;
                }
            }

            cpu.TickTimers();
        }

        return true;
    }
}
