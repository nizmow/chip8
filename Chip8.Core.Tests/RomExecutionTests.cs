namespace Chip8.Core.Tests;

using FluentAssertions;

public sealed class RomExecutionTests
{
    [Fact]
    public void SimpleInlineRom_ExecutionChangesFrameBuffer()
    {
        // Program:
        // 00E0 - clear screen
        // A300 - I = 0x300
        // 6000 - V0 = 0
        // 6100 - V1 = 0
        // D015 - draw 5-byte sprite at (V0, V1)
        var cpu = Chip8TestHelpers.CreateCpuWithProgram(
            0x00, 0xE0,
            0xA3, 0x00,
            0x60, 0x00,
            0x61, 0x00,
            0xD0, 0x15);

        // Sprite at I (hex digit 0 shape, 4x5)
        cpu.State.Memory[0x300] = 0xF0;
        cpu.State.Memory[0x301] = 0x90;
        cpu.State.Memory[0x302] = 0x90;
        cpu.State.Memory[0x303] = 0x90;
        cpu.State.Memory[0x304] = 0xF0;

        Chip8TestHelpers.ExecuteCycles(cpu, 5);

        cpu.State.FrameBuffer.Should().Contain(pixel => pixel);
    }
}
