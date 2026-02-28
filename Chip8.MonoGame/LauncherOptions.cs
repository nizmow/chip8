using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Chip8.MonoGame;

internal sealed class LauncherOptions
{
    public const double DefaultCpuHz = 1800.0;
    public const double TimerHz = 60.0;

    public string? RequestedRom { get; init; }
    public double CpuHz { get; init; } = DefaultCpuHz;
    public int? Cycles { get; init; }
    public int? Frames { get; init; }
    public string? ScriptPath { get; init; }
    public bool TraceInput { get; init; }
    public bool DumpState { get; init; }
    public bool DumpFramebuffer { get; init; }
    public bool DumpMemory { get; init; }
    public bool Debugger { get; init; }
    public bool Headless { get; init; }
    public bool ListRoms { get; init; }
}

internal static class RomLocator
{
    private static readonly string[] Patterns = ["*.ch8", "*.rom", "*.bin"];

    public static IReadOnlyList<string> FindAvailableRoms()
    {
        return GetCandidateDirectories()
            .Where(Directory.Exists)
            .SelectMany(directory => Patterns.SelectMany(pattern => Directory.GetFiles(directory, pattern)))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(path => path, StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    public static string? ResolveRomPath(string? requestedRom)
    {
        var roms = FindAvailableRoms();
        if (roms.Count == 0)
        {
            return null;
        }

        if (string.IsNullOrWhiteSpace(requestedRom))
        {
            return roms[0];
        }

        if (File.Exists(requestedRom))
        {
            return Path.GetFullPath(requestedRom);
        }

        return roms.FirstOrDefault(path =>
            string.Equals(Path.GetFileName(path), requestedRom, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(Path.GetFileNameWithoutExtension(path), requestedRom, StringComparison.OrdinalIgnoreCase));
    }

    private static IEnumerable<string> GetCandidateDirectories()
    {
        var baseDirectory = AppContext.BaseDirectory;
        yield return Path.Combine(baseDirectory, "roms");
        yield return Path.GetFullPath(Path.Combine(baseDirectory, "..", "..", "..", "..", "roms"));
    }
}
