namespace Chip8.Core.Tests;

using FluentAssertions;

public sealed class TimerAndMiscOpcodeTests
{
    [Fact]
    public void Step_WithFX07_LoadsDelayTimerIntoVx()
    {
        var cpu = Chip8TestHelpers.CreateCpuWithProgram(Chip8TestHelpers.GetDelayTimer(0xA));
        cpu.State.DelayTimer = 0x2A;

        var opcode = cpu.Step();

        opcode.Should().Be(0xFA07);
        cpu.State.V[0xA].Should().Be(0x2A);
    }

    [Fact]
    public void Step_WithFX15_SetsDelayTimerFromVx()
    {
        var cpu = Chip8TestHelpers.CreateCpuWithProgram(Chip8TestHelpers.SetDelayTimer(0xA));
        cpu.State.V[0xA] = 0x2A;

        cpu.Step();

        cpu.State.DelayTimer.Should().Be(0x2A);
    }

    [Fact]
    public void Step_WithFX18_SetsSoundTimerFromVx()
    {
        var cpu = Chip8TestHelpers.CreateCpuWithProgram(Chip8TestHelpers.SetSoundTimer(0xA));
        cpu.State.V[0xA] = 0x2A;

        cpu.Step();

        cpu.State.SoundTimer.Should().Be(0x2A);
    }

    [Fact]
    public void Step_WithFX1E_AddsVxToI()
    {
        var cpu = Chip8TestHelpers.CreateCpuWithProgram(Chip8TestHelpers.AddI(0xA));
        cpu.State.I = 0x300;
        cpu.State.V[0xA] = 0x20;

        cpu.Step();

        cpu.State.I.Should().Be(0x320);
    }

    [Fact]
    public void Step_WithFX0A_WithoutPressedKey_RepeatsSameInstruction()
    {
        var cpu = Chip8TestHelpers.CreateCpuWithProgram(Chip8TestHelpers.WaitForKey(0xA));

        cpu.Step();

        cpu.State.ProgramCounter.Should().Be((ushort)Chip8State.ProgramStart);
        cpu.State.V[0xA].Should().Be(0x00);
    }

    [Fact]
    public void Step_WithFX0A_WithPressedKey_StoresKeyIndexAndAdvances()
    {
        var cpu = Chip8TestHelpers.CreateCpuWithProgram(Chip8TestHelpers.WaitForKey(0xA));
        cpu.State.Keys[0x5] = true;

        cpu.Step();

        cpu.State.V[0xA].Should().Be(0x05);
        cpu.State.ProgramCounter.Should().Be((ushort)(Chip8State.ProgramStart + 2));
    }
}
