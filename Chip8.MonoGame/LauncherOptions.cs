using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Chip8.MonoGame;

internal sealed class LauncherOptions
{
    public string? RequestedRom { get; init; }
    public int? Cycles { get; init; }
    public bool DumpFramebuffer { get; init; }
    public bool DumpMemory { get; init; }
    public bool Headless { get; init; }
    public bool ListRoms { get; init; }

    public static LauncherOptions Parse(string[] args)
    {
        string? requestedRom = null;
        int? cycles = null;
        var dumpFramebuffer = false;
        var dumpMemory = false;
        var headless = false;
        var listRoms = false;

        for (var i = 0; i < args.Length; i++)
        {
            switch (args[i])
            {
                case "--list-roms":
                case "-l":
                    listRoms = true;
                    break;

                case "--headless":
                    headless = true;
                    break;

                case "--dump-framebuffer":
                    dumpFramebuffer = true;
                    break;

                case "--dump-memory":
                    dumpMemory = true;
                    break;

                case "--cycles":
                    if (i + 1 >= args.Length)
                    {
                        throw new ArgumentException("Missing value for --cycles.");
                    }

                    if (!int.TryParse(args[++i], out var parsedCycles) || parsedCycles < 0)
                    {
                        throw new ArgumentException("Invalid value for --cycles. Expected a non-negative integer.");
                    }

                    cycles = parsedCycles;
                    break;

                case "--rom":
                case "-r":
                    if (i + 1 >= args.Length)
                    {
                        throw new ArgumentException("Missing value for --rom.");
                    }

                    requestedRom = args[++i];
                    break;

                default:
                    throw new ArgumentException($"Unknown argument: {args[i]}");
            }
        }

        return new LauncherOptions
        {
            Cycles = cycles,
            DumpFramebuffer = dumpFramebuffer,
            DumpMemory = dumpMemory,
            Headless = headless || dumpFramebuffer || dumpMemory || cycles.HasValue,
            RequestedRom = requestedRom,
            ListRoms = listRoms
        };
    }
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
