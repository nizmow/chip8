using System;
using System.IO;
using Chip8.MonoGame;

try
{
    var options = LauncherOptions.Parse(args);
    if (options.ListRoms)
    {
        var roms = RomLocator.FindAvailableRoms();
        if (roms.Count == 0)
        {
            Console.WriteLine("No ROMs found in ./roms.");
            return;
        }

        Console.WriteLine("Available ROMs:");
        foreach (var rom in roms)
        {
            Console.WriteLine($"- {Path.GetFileName(rom)}");
        }

        return;
    }

    var romPath = RomLocator.ResolveRomPath(options.RequestedRom);
    if (options.RequestedRom is not null && romPath is null)
    {
        Console.Error.WriteLine($"ROM not found: {options.RequestedRom}");
        Environment.ExitCode = 1;
        return;
    }

    if (options.Debugger)
    {
        Environment.ExitCode = DebuggerRunner.Run(romPath, options);
        return;
    }

    if (options.Headless)
    {
        Environment.ExitCode = HeadlessRunner.Run(romPath, options);
        return;
    }

    using var game = new Game1(romPath, options.CpuHz, options.TraceInput);
    game.Run();
}
catch (ArgumentException ex)
{
    Console.Error.WriteLine(ex.Message);
    Console.Error.WriteLine(
        "Usage: dotnet run --project Chip8.MonoGame -- " +
        "[--list-roms] [--rom <name-or-path>] [--debugger] [--headless] [--trace-input] [--cpu-hz <n>] [--cycles <n>] [--frames <n>] [--script <path>] [--dump-framebuffer] [--dump-memory]");
    Environment.ExitCode = 1;
}
