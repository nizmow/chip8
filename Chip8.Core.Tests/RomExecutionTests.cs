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
            Chip8TestHelpers.ClearScreen(),
            Chip8TestHelpers.SetI(0x300),
            Chip8TestHelpers.SetV(0, 0x00),
            Chip8TestHelpers.SetV(1, 0x00),
            Chip8TestHelpers.Draw(0, 1, 5));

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
