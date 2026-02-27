namespace Chip8.Core.Tests;

using FluentAssertions;

public sealed class CpuFetchDecodeExecuteTests
{
    [Fact]
    public void Step_With1Nnn_JumpsToAddressNnn()
    {
        var cpu = Chip8TestHelpers.CreateCpuWithProgram(Chip8TestHelpers.Jump(0x234));

        var opcode = cpu.Step();

        opcode.Should().Be(0x1234);
        cpu.State.ProgramCounter.Should().Be(0x0234);
    }

    [Fact]
    public void Step_WithANnn_SetsIRegisterToAddressNnn()
    {
        var cpu = Chip8TestHelpers.CreateCpuWithProgram(Chip8TestHelpers.SetI(0xBCD));

        var opcode = cpu.Step();

        opcode.Should().Be(0xABCD);
        cpu.State.I.Should().Be(0x0BCD);
        cpu.State.ProgramCounter.Should().Be((ushort)(Chip8State.ProgramStart + 2));
    }

    [Fact]
    public void Step_With6Xnn_SetsRegisterVXToImmediateValue()
    {
        var cpu = Chip8TestHelpers.CreateCpuWithProgram(Chip8TestHelpers.SetV(0xA, 0xBC));

        var opcode = cpu.Step();

        opcode.Should().Be(0x6ABC);
        cpu.State.V[0xA].Should().Be(0xBC);
        cpu.State.ProgramCounter.Should().Be((ushort)(Chip8State.ProgramStart + 2));
    }

    [Fact]
    public void Step_With7Xnn_AddsImmediateToRegisterVX()
    {
        var cpu = Chip8TestHelpers.CreateCpuWithProgram(Chip8TestHelpers.AddV(0xA, 0x10));
        cpu.State.V[0xA] = 0x05;

        var opcode = cpu.Step();

        opcode.Should().Be(0x7A10);
        cpu.State.V[0xA].Should().Be(0x15);
        cpu.State.ProgramCounter.Should().Be((ushort)(Chip8State.ProgramStart + 2));
    }

    [Fact]
    public void Step_With7Xnn_WrapsOnOverflow()
    {
        var cpu = Chip8TestHelpers.CreateCpuWithProgram(Chip8TestHelpers.AddV(0xA, 0x02));
        cpu.State.V[0xA] = 0xFF;

        var opcode = cpu.Step();

        opcode.Should().Be(0x7A02);
        cpu.State.V[0xA].Should().Be(0x01);
        cpu.State.ProgramCounter.Should().Be((ushort)(Chip8State.ProgramStart + 2));
    }

    [Fact]
    public void Step_WithUnknownOpcode_ThrowsInvalidOperationException()
    {
        var cpu = Chip8TestHelpers.CreateCpuWithProgram(0xFF, 0xFF);

        var act = () => cpu.Step();

        act.Should()
            .Throw<InvalidOperationException>()
            .WithMessage("*0xFFFF*");
        cpu.State.ProgramCounter.Should().Be((ushort)(Chip8State.ProgramStart + 2));
    }
}
