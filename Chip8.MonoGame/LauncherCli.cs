using System;
using System.CommandLine;
using System.CommandLine.Parsing;
using System.IO;

namespace Chip8.MonoGame;

internal static class LauncherCli
{
    public static int Invoke(string[] args)
    {
        var listRomsOption = new Option<bool>("--list-roms")
        {
            Description = "List ROMs available in ./roms."
        };
        listRomsOption.Aliases.Add("-l");

        var romOption = new Option<string?>("--rom")
        {
            Description = "ROM filename or explicit path."
        };
        romOption.Aliases.Add("-r");

        var headlessOption = new Option<bool>("--headless")
        {
            Description = "Run without opening the MonoGame window."
        };
        var debuggerOption = new Option<bool>("--debugger")
        {
            Description = "Run the interactive console debugger."
        };
        debuggerOption.Aliases.Add("--debug");

        var traceInputOption = new Option<bool>("--trace-input")
        {
            Description = "Trace input-related execution in the GUI frontend."
        };
        var dumpStateOption = new Option<bool>("--dump-state")
        {
            Description = "Dump VM state to stdout in headless mode."
        };
        var dumpFramebufferOption = new Option<bool>("--dump-framebuffer")
        {
            Description = "Dump the framebuffer to stdout in headless mode."
        };
        var dumpMemoryOption = new Option<bool>("--dump-memory")
        {
            Description = "Dump memory to stdout in headless mode."
        };
        var cpuHzOption = new Option<double>("--cpu-hz")
        {
            Description = "CPU instruction rate in Hz.",
            DefaultValueFactory = _ => LauncherOptions.DefaultCpuHz
        };
        var cyclesOption = new Option<int?>("--cycles")
        {
            Description = "Execute a fixed number of cycles in headless mode."
        };
        var framesOption = new Option<int?>("--frames")
        {
            Description = "Execute a fixed number of frames in headless mode."
        };
        var scriptOption = new Option<string?>("--script")
        {
            Description = "Path to a scripted input JSON file for headless frame runs."
        };

        cpuHzOption.Validators.Add(static result =>
        {
            if (result.GetValueOrDefault<double>() <= 0)
            {
                result.AddError("--cpu-hz must be a positive number.");
            }
        });

        cyclesOption.Validators.Add(static result =>
        {
            var value = result.GetValueOrDefault<int?>();
            if (value is < 0)
            {
                result.AddError("--cycles must be a non-negative integer.");
            }
        });

        framesOption.Validators.Add(static result =>
        {
            var value = result.GetValueOrDefault<int?>();
            if (value is < 0)
            {
                result.AddError("--frames must be a non-negative integer.");
            }
        });

        var rootCommand = new RootCommand("CHIP-8 emulator with MonoGame frontend, headless harness, and debugger.")
        {
            listRomsOption,
            romOption,
            headlessOption,
            debuggerOption,
            traceInputOption,
            cpuHzOption,
            cyclesOption,
            framesOption,
            scriptOption,
            dumpStateOption,
            dumpFramebufferOption,
            dumpMemoryOption
        };

        rootCommand.SetAction(parseResult =>
        {
            var options = CreateOptions(
                parseResult,
                listRomsOption,
                romOption,
                headlessOption,
                debuggerOption,
                traceInputOption,
                cpuHzOption,
                cyclesOption,
                framesOption,
                scriptOption,
                dumpStateOption,
                dumpFramebufferOption,
                dumpMemoryOption);

            return Run(options);
        });

        return rootCommand.Parse(args).Invoke();
    }

    private static LauncherOptions CreateOptions(
        ParseResult parseResult,
        Option<bool> listRomsOption,
        Option<string?> romOption,
        Option<bool> headlessOption,
        Option<bool> debuggerOption,
        Option<bool> traceInputOption,
        Option<double> cpuHzOption,
        Option<int?> cyclesOption,
        Option<int?> framesOption,
        Option<string?> scriptOption,
        Option<bool> dumpStateOption,
        Option<bool> dumpFramebufferOption,
        Option<bool> dumpMemoryOption)
    {
        var dumpState = parseResult.GetValue(dumpStateOption);
        var dumpFramebuffer = parseResult.GetValue(dumpFramebufferOption);
        var dumpMemory = parseResult.GetValue(dumpMemoryOption);
        var cycles = parseResult.GetValue(cyclesOption);
        var frames = parseResult.GetValue(framesOption);
        var scriptPath = parseResult.GetValue(scriptOption);

        return new LauncherOptions
        {
            RequestedRom = parseResult.GetValue(romOption),
            CpuHz = parseResult.GetValue(cpuHzOption),
            Cycles = cycles,
            Frames = frames,
            ScriptPath = scriptPath,
            TraceInput = parseResult.GetValue(traceInputOption),
            DumpState = dumpState,
            DumpFramebuffer = dumpFramebuffer,
            DumpMemory = dumpMemory,
            Debugger = parseResult.GetValue(debuggerOption),
            Headless = parseResult.GetValue(headlessOption) || dumpState || dumpFramebuffer || dumpMemory || cycles.HasValue || frames.HasValue || scriptPath is not null,
            ListRoms = parseResult.GetValue(listRomsOption)
        };
    }

    private static int Run(LauncherOptions options)
    {
        if (options.ListRoms)
        {
            var roms = RomLocator.FindAvailableRoms();
            if (roms.Count == 0)
            {
                Console.WriteLine("No ROMs found in ./roms.");
                return 0;
            }

            Console.WriteLine("Available ROMs:");
            foreach (var rom in roms)
            {
                Console.WriteLine($"- {Path.GetFileName(rom)}");
            }

            return 0;
        }

        var romPath = RomLocator.ResolveRomPath(options.RequestedRom);
        if (options.RequestedRom is not null && romPath is null)
        {
            Console.Error.WriteLine($"ROM not found: {options.RequestedRom}");
            return 1;
        }

        if (options.Debugger)
        {
            return DebuggerRunner.Run(romPath, options);
        }

        if (options.Headless)
        {
            return HeadlessRunner.Run(romPath, options);
        }

        using var game = new Game1(romPath, options.CpuHz, options.TraceInput);
        game.Run();
        return 0;
    }
}
