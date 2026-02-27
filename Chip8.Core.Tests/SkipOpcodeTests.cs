namespace Chip8.Core.Tests;

using FluentAssertions;

public sealed class SkipOpcodeTests
{
    [Fact]
    public void Step_With3Xnn_AndEqualValue_SkipsNextInstruction()
    {
        var cpu = Chip8TestHelpers.CreateCpuWithProgram(Chip8TestHelpers.SkipIfEqual(0xA, 0xBC));
        cpu.State.V[0xA] = 0xBC;

        cpu.Step();

        cpu.State.ProgramCounter.Should().Be((ushort)(Chip8State.ProgramStart + 4));
    }

    [Fact]
    public void Step_With3Xnn_AndDifferentValue_DoesNotSkip()
    {
        var cpu = Chip8TestHelpers.CreateCpuWithProgram(Chip8TestHelpers.SkipIfEqual(0xA, 0xBC));
        cpu.State.V[0xA] = 0x00;

        cpu.Step();

        cpu.State.ProgramCounter.Should().Be((ushort)(Chip8State.ProgramStart + 2));
    }

    [Fact]
    public void Step_With4Xnn_AndDifferentValue_SkipsNextInstruction()
    {
        var cpu = Chip8TestHelpers.CreateCpuWithProgram(Chip8TestHelpers.SkipIfNotEqual(0xA, 0xBC));
        cpu.State.V[0xA] = 0x00;

        cpu.Step();

        cpu.State.ProgramCounter.Should().Be((ushort)(Chip8State.ProgramStart + 4));
    }

    [Fact]
    public void Step_With4Xnn_AndEqualValue_DoesNotSkip()
    {
        var cpu = Chip8TestHelpers.CreateCpuWithProgram(Chip8TestHelpers.SkipIfNotEqual(0xA, 0xBC));
        cpu.State.V[0xA] = 0xBC;

        cpu.Step();

        cpu.State.ProgramCounter.Should().Be((ushort)(Chip8State.ProgramStart + 2));
    }

    [Fact]
    public void Step_With5Xy0_AndEqualRegisters_SkipsNextInstruction()
    {
        var cpu = Chip8TestHelpers.CreateCpuWithProgram(Chip8TestHelpers.SkipIfRegistersEqual(0xA, 0xB));
        cpu.State.V[0xA] = 0x42;
        cpu.State.V[0xB] = 0x42;

        cpu.Step();

        cpu.State.ProgramCounter.Should().Be((ushort)(Chip8State.ProgramStart + 4));
    }

    [Fact]
    public void Step_With5Xy0_AndDifferentRegisters_DoesNotSkip()
    {
        var cpu = Chip8TestHelpers.CreateCpuWithProgram(Chip8TestHelpers.SkipIfRegistersEqual(0xA, 0xB));
        cpu.State.V[0xA] = 0x42;
        cpu.State.V[0xB] = 0x24;

        cpu.Step();

        cpu.State.ProgramCounter.Should().Be((ushort)(Chip8State.ProgramStart + 2));
    }

    [Fact]
    public void Step_With9Xy0_AndDifferentRegisters_SkipsNextInstruction()
    {
        var cpu = Chip8TestHelpers.CreateCpuWithProgram(Chip8TestHelpers.SkipIfRegistersNotEqual(0xA, 0xB));
        cpu.State.V[0xA] = 0x42;
        cpu.State.V[0xB] = 0x24;

        cpu.Step();

        cpu.State.ProgramCounter.Should().Be((ushort)(Chip8State.ProgramStart + 4));
    }

    [Fact]
    public void Step_With9Xy0_AndEqualRegisters_DoesNotSkip()
    {
        var cpu = Chip8TestHelpers.CreateCpuWithProgram(Chip8TestHelpers.SkipIfRegistersNotEqual(0xA, 0xB));
        cpu.State.V[0xA] = 0x42;
        cpu.State.V[0xB] = 0x42;

        cpu.Step();

        cpu.State.ProgramCounter.Should().Be((ushort)(Chip8State.ProgramStart + 2));
    }
}
