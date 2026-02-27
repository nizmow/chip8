namespace Chip8.Core.Tests;

using FluentAssertions;

public sealed class DisplayBufferTests
{
    [Fact]
    public void Step_With00E0_ClearsFrameBuffer()
    {
        var cpu = Chip8TestHelpers.CreateCpuWithProgram(Chip8TestHelpers.ClearScreen());
        cpu.State.FrameBuffer[0] = true;
        cpu.State.FrameBuffer[25] = true;
        cpu.State.FrameBuffer[^1] = true;

        var opcode = cpu.Step();

        opcode.Should().Be(0x00E0);
        cpu.State.FrameBuffer.Should().AllSatisfy(pixel => pixel.Should().BeFalse());
        cpu.State.ProgramCounter.Should().Be((ushort)(Chip8State.ProgramStart + 2));
    }

    [Fact]
    public void Step_WithDxyn_DrawsSpriteRowAtVxVy()
    {
        var cpu = Chip8TestHelpers.CreateCpuWithProgram(Chip8TestHelpers.Draw(0, 1, 1));
        cpu.State.I = 0x300;
        cpu.State.Memory[0x300] = 0b1111_0000;
        cpu.State.V[0] = 0;
        cpu.State.V[1] = 0;

        var opcode = cpu.Step();

        opcode.Should().Be(0xD011);
        Pixel(cpu, 0, 0).Should().BeTrue();
        Pixel(cpu, 1, 0).Should().BeTrue();
        Pixel(cpu, 2, 0).Should().BeTrue();
        Pixel(cpu, 3, 0).Should().BeTrue();
        Pixel(cpu, 4, 0).Should().BeFalse();
        cpu.State.V[0xF].Should().Be((byte)0);
    }

    [Fact]
    public void Step_WithDxyn_XorDrawsAndSetsCollisionFlag()
    {
        var cpu = Chip8TestHelpers.CreateCpuWithProgram(
            Chip8TestHelpers.Draw(0, 1, 1),
            Chip8TestHelpers.Draw(0, 1, 1));
        cpu.State.I = 0x300;
        cpu.State.Memory[0x300] = 0b1111_0000;
        cpu.State.V[0] = 0;
        cpu.State.V[1] = 0;

        cpu.Step();
        cpu.Step();

        Pixel(cpu, 0, 0).Should().BeFalse();
        Pixel(cpu, 1, 0).Should().BeFalse();
        Pixel(cpu, 2, 0).Should().BeFalse();
        Pixel(cpu, 3, 0).Should().BeFalse();
        cpu.State.V[0xF].Should().Be((byte)1);
    }

    [Fact]
    public void Step_WithDxyn_UsesNRowsStartingAtI()
    {
        var cpu = Chip8TestHelpers.CreateCpuWithProgram(Chip8TestHelpers.Draw(0, 1, 2));
        cpu.State.I = 0x300;
        cpu.State.Memory[0x300] = 0b1000_0000;
        cpu.State.Memory[0x301] = 0b0100_0000;
        cpu.State.V[0] = 0;
        cpu.State.V[1] = 0;

        cpu.Step();

        Pixel(cpu, 0, 0).Should().BeTrue();
        Pixel(cpu, 1, 0).Should().BeFalse();
        Pixel(cpu, 1, 1).Should().BeTrue();
        Pixel(cpu, 0, 1).Should().BeFalse();
    }

    [Fact]
    public void Step_WithDxyn_WrapsAtDisplayEdges()
    {
        var cpu = Chip8TestHelpers.CreateCpuWithProgram(Chip8TestHelpers.Draw(0, 1, 2));
        cpu.State.I = 0x300;
        cpu.State.Memory[0x300] = 0b1000_0000;
        cpu.State.Memory[0x301] = 0b1000_0000;
        cpu.State.V[0] = (byte)(Chip8State.DisplayWidth - 1);
        cpu.State.V[1] = (byte)(Chip8State.DisplayHeight - 1);

        cpu.Step();

        Pixel(cpu, Chip8State.DisplayWidth - 1, Chip8State.DisplayHeight - 1).Should().BeTrue();
        Pixel(cpu, Chip8State.DisplayWidth - 1, 0).Should().BeTrue();
    }

    private static bool Pixel(Chip8Cpu cpu, int x, int y)
    {
        var index = (y * Chip8State.DisplayWidth) + x;
        return cpu.State.FrameBuffer[index];
    }
}
