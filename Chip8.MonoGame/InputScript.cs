using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace Chip8.MonoGame;

internal sealed class InputEvent
{
    public int Frame { get; init; }
    public string Key { get; init; } = string.Empty;
    public string Action { get; init; } = string.Empty;
}

internal static class InputScript
{
    public static IReadOnlyList<InputEvent> Load(string path)
    {
        var json = File.ReadAllText(path);
        var events = JsonSerializer.Deserialize<List<InputEvent>>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        if (events is null)
        {
            throw new ArgumentException($"Unable to parse input script: {path}");
        }

        foreach (var inputEvent in events)
        {
            if (inputEvent.Frame < 0)
            {
                throw new ArgumentException("Input script frames must be non-negative.");
            }

            if (ParseChipKey(inputEvent.Key) is null)
            {
                throw new ArgumentException($"Invalid CHIP-8 key in script: {inputEvent.Key}");
            }

            if (!string.Equals(inputEvent.Action, "down", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(inputEvent.Action, "up", StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException($"Invalid input action in script: {inputEvent.Action}");
            }
        }

        return events
            .OrderBy(inputEvent => inputEvent.Frame)
            .ToArray();
    }

    public static byte? ParseChipKey(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            return null;
        }

        if (byte.TryParse(key, System.Globalization.NumberStyles.HexNumber, null, out var hexKey) &&
            hexKey < 0x10)
        {
            return hexKey;
        }

        return null;
    }
}
