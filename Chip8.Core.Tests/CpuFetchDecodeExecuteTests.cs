namespace Chip8.Core.Tests;

using FluentAssertions;

public sealed class CpuFetchDecodeExecuteTests
{
    [Fact]
    public void Step_FetchesTwoBytesAndIncrementsProgramCounterByTwo()
    {
        var cpu = new Chip8Cpu();
        cpu.State.Memory[Chip8State.ProgramStart] = 0x12;
        cpu.State.Memory[Chip8State.ProgramStart + 1] = 0x34;

        var opcode = cpu.Step();

        opcode.Should().Be(0x1234);
        cpu.State.ProgramCounter.Should().Be((ushort)(Chip8State.ProgramStart + 2));
    }
}
