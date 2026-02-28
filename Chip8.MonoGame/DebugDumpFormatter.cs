using System;
using System.Text;
using Chip8.Core;

namespace Chip8.MonoGame;

internal static class DebugDumpFormatter
{
    public static string FormatFramebuffer(Chip8State state)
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

    public static string FormatMemory(Chip8State state, int startAddress = 0, int length = Chip8State.MemorySize)
    {
        startAddress = Math.Clamp(startAddress, 0, Chip8State.MemorySize - 1);
        length = Math.Clamp(length, 1, Chip8State.MemorySize - startAddress);

        var builder = new StringBuilder();
        var endAddress = startAddress + length;
        for (var address = startAddress; address < endAddress; address += 16)
        {
            builder.Append(address.ToString("X3"));
            builder.Append(": ");

            var rowEnd = Math.Min(address + 16, endAddress);
            for (var current = address; current < rowEnd; current++)
            {
                if (current > address)
                {
                    builder.Append(' ');
                }

                builder.Append(state.Memory[current].ToString("X2"));
            }

            if (rowEnd < endAddress)
            {
                builder.AppendLine();
            }
        }

        return builder.ToString();
    }

    public static string FormatState(Chip8State state)
    {
        var builder = new StringBuilder();
        builder.AppendLine($"PC={state.ProgramCounter:X3} I={state.I:X3} SP={state.StackPointer:X2} DT={state.DelayTimer:X2} ST={state.SoundTimer:X2}");
        var pendingKey = state.PeekPendingKeyPress();
        builder.AppendLine($"PendingKeys={(pendingKey is byte key ? $"{key:X1} ({state.PendingKeyPressCount})" : "-")}");
        for (var i = 0; i < Chip8State.RegisterCount; i++)
        {
            if (i > 0 && i % 8 == 0)
            {
                builder.AppendLine();
            }

            if (i > 0 && i % 8 != 0)
            {
                builder.Append(' ');
            }

            builder.Append($"V{i:X1}={state.V[i]:X2}");
        }

        return builder.ToString();
    }
}
