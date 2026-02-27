namespace Chip8.Core.Tests;

using FluentAssertions;

public sealed class MemoryAndRomLoadTests
{
    [Fact]
    public void Reset_InitializesExpectedBaselineState()
    {
        var cpu = new Chip8Cpu();

        cpu.State.ProgramCounter.Should().Be((ushort)Chip8State.ProgramStart);
        cpu.State.I.Should().Be((ushort)0);
        cpu.State.StackPointer.Should().Be((byte)0);
        cpu.State.DelayTimer.Should().Be((byte)0);
        cpu.State.SoundTimer.Should().Be((byte)0);
        cpu.State.V.Should().AllSatisfy(value => value.Should().Be((byte)0));
        cpu.State.Memory.Should().AllSatisfy(value => value.Should().Be((byte)0));
        cpu.State.Stack.Should().AllSatisfy(value => value.Should().Be((ushort)0));
        cpu.State.Keys.Should().AllSatisfy(value => value.Should().BeFalse());
        cpu.State.FrameBuffer.Should().AllSatisfy(value => value.Should().BeFalse());
    }

    [Fact]
    public void LoadRom_CopiesBytesToProgramStartAddress()
    {
        var cpu = new Chip8Cpu();
        byte[] rom = [0xAA, 0xBB, 0xCC];

        cpu.LoadRom(rom);

        cpu.State.Memory[Chip8State.ProgramStart].Should().Be((byte)0xAA);
        cpu.State.Memory[Chip8State.ProgramStart + 1].Should().Be((byte)0xBB);
        cpu.State.Memory[Chip8State.ProgramStart + 2].Should().Be((byte)0xCC);
        cpu.State.Memory[Chip8State.ProgramStart - 1].Should().Be((byte)0);
    }
}
