using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Chip8.MonoGame;

internal sealed class LauncherOptions
{
    public string? RequestedRom { get; init; }
    public bool ListRoms { get; init; }

    public static LauncherOptions Parse(string[] args)
    {
        string? requestedRom = null;
        var listRoms = false;

        for (var i = 0; i < args.Length; i++)
        {
            switch (args[i])
            {
                case "--list-roms":
                case "-l":
                    listRoms = true;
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
