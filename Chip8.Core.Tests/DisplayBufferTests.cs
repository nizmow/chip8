namespace Chip8.Core.Tests;

using FluentAssertions;

public sealed class DisplayBufferTests
{
    [Fact]
    public void Step_With00E0_ClearsFrameBuffer()
    {
        var cpu = Chip8TestHelpers.CreateCpuWithProgram(0x00, 0xE0);
        cpu.State.FrameBuffer[0] = true;
        cpu.State.FrameBuffer[25] = true;
        cpu.State.FrameBuffer[^1] = true;

        var opcode = cpu.Step();

        opcode.Should().Be(0x00E0);
        cpu.State.FrameBuffer.Should().AllSatisfy(pixel => pixel.Should().BeFalse());
        cpu.State.ProgramCounter.Should().Be((ushort)(Chip8State.ProgramStart + 2));
    }
}
