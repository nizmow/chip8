namespace Chip8.Core.Tests;

using FluentAssertions;

public sealed class StackAndFlowTests
{
    [Fact]
    public void Step_With2Nnn_PushesReturnAddressAndJumpsToSubroutine()
    {
        var cpu = Chip8TestHelpers.CreateCpuWithProgram(Chip8TestHelpers.Call(0x234));

        var opcode = cpu.Step();

        opcode.Should().Be(0x2234);
        cpu.State.StackPointer.Should().Be((byte)1);
        cpu.State.Stack[0].Should().Be((ushort)(Chip8State.ProgramStart + 2));
        cpu.State.ProgramCounter.Should().Be(0x0234);
    }

    [Fact]
    public void Step_With00Ee_PopsReturnAddressAndReturns()
    {
        var cpu = Chip8TestHelpers.CreateCpuWithProgram(Chip8TestHelpers.Return());
        cpu.State.StackPointer = 1;
        cpu.State.Stack[0] = 0x0345;

        var opcode = cpu.Step();

        opcode.Should().Be(0x00EE);
        cpu.State.StackPointer.Should().Be((byte)0);
        cpu.State.ProgramCounter.Should().Be(0x0345);
    }

    [Fact]
    public void CallThenReturn_ResumesExecutionAfterCallSite()
    {
        var cpu = new Chip8Cpu();
        Chip8TestHelpers.Program(
            Chip8TestHelpers.Call(0x208),
            Chip8TestHelpers.SetV(0xA, 0x01))
            .CopyTo(cpu.State.Memory.AsSpan(Chip8State.ProgramStart));
        Chip8TestHelpers.Op(Chip8TestHelpers.Return())
            .CopyTo(cpu.State.Memory.AsSpan(0x208));

        cpu.Step();
        cpu.Step();
        cpu.Step();

        cpu.State.V[0xA].Should().Be(0x01);
        cpu.State.StackPointer.Should().Be((byte)0);
        cpu.State.ProgramCounter.Should().Be(0x0204);
    }
}
