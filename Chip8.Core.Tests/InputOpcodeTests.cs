namespace Chip8.Core.Tests;

using FluentAssertions;

public sealed class InputOpcodeTests
{
    [Fact]
    public void Step_WithEX9E_AndKeyPressed_SkipsNextInstruction()
    {
        var cpu = Chip8TestHelpers.CreateCpuWithProgram(Chip8TestHelpers.SkipIfKeyPressed(0xA));
        cpu.State.V[0xA] = 0x5;
        cpu.State.Keys[0x5] = true;

        cpu.Step();

        cpu.State.ProgramCounter.Should().Be((ushort)(Chip8State.ProgramStart + 4));
    }

    [Fact]
    public void Step_WithEX9E_AndKeyNotPressed_DoesNotSkip()
    {
        var cpu = Chip8TestHelpers.CreateCpuWithProgram(Chip8TestHelpers.SkipIfKeyPressed(0xA));
        cpu.State.V[0xA] = 0x5;

        cpu.Step();

        cpu.State.ProgramCounter.Should().Be((ushort)(Chip8State.ProgramStart + 2));
    }

    [Fact]
    public void Step_WithEXA1_AndKeyNotPressed_SkipsNextInstruction()
    {
        var cpu = Chip8TestHelpers.CreateCpuWithProgram(Chip8TestHelpers.SkipIfKeyNotPressed(0xA));
        cpu.State.V[0xA] = 0x5;

        cpu.Step();

        cpu.State.ProgramCounter.Should().Be((ushort)(Chip8State.ProgramStart + 4));
    }

    [Fact]
    public void Step_WithEXA1_AndKeyPressed_DoesNotSkip()
    {
        var cpu = Chip8TestHelpers.CreateCpuWithProgram(Chip8TestHelpers.SkipIfKeyNotPressed(0xA));
        cpu.State.V[0xA] = 0x5;
        cpu.State.Keys[0x5] = true;

        cpu.Step();

        cpu.State.ProgramCounter.Should().Be((ushort)(Chip8State.ProgramStart + 2));
    }
}
