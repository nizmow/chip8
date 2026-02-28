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
    public void Step_WithFX33_StoresBcdDigitsOfVxAtI()
    {
        var cpu = Chip8TestHelpers.CreateCpuWithProgram(Chip8TestHelpers.StoreBcd(0xA));
        cpu.State.I = 0x300;
        cpu.State.V[0xA] = 231;

        cpu.Step();

        cpu.State.Memory[0x300].Should().Be(2);
        cpu.State.Memory[0x301].Should().Be(3);
        cpu.State.Memory[0x302].Should().Be(1);
        cpu.State.I.Should().Be(0x300);
    }

    [Fact]
    public void Step_WithFX55_StoresV0ThroughVxIntoMemoryStartingAtI()
    {
        var cpu = Chip8TestHelpers.CreateCpuWithProgram(Chip8TestHelpers.StoreRegisters(0x2));
        cpu.State.I = 0x300;
        cpu.State.V[0] = 0x11;
        cpu.State.V[1] = 0x22;
        cpu.State.V[2] = 0x33;

        cpu.Step();

        cpu.State.Memory[0x300].Should().Be(0x11);
        cpu.State.Memory[0x301].Should().Be(0x22);
        cpu.State.Memory[0x302].Should().Be(0x33);
        cpu.State.I.Should().Be(0x300);
    }

    [Fact]
    public void Step_WithFX65_LoadsV0ThroughVxFromMemoryStartingAtI()
    {
        var cpu = Chip8TestHelpers.CreateCpuWithProgram(Chip8TestHelpers.LoadRegisters(0x2));
        cpu.State.I = 0x300;
        cpu.State.Memory[0x300] = 0x11;
        cpu.State.Memory[0x301] = 0x22;
        cpu.State.Memory[0x302] = 0x33;

        cpu.Step();

        cpu.State.V[0].Should().Be(0x11);
        cpu.State.V[1].Should().Be(0x22);
        cpu.State.V[2].Should().Be(0x33);
        cpu.State.I.Should().Be(0x300);
    }

    [Fact]
    public void Step_WithFX0A_WithoutPressedKey_RepeatsSameInstruction()
    {
        var cpu = Chip8TestHelpers.CreateCpuWithProgram(Chip8TestHelpers.WaitForKey(0xA));

        cpu.Step();

        cpu.State.IsWaitingForKey.Should().BeTrue();
        cpu.State.ProgramCounter.Should().Be((ushort)Chip8State.ProgramStart);
        cpu.State.V[0xA].Should().Be(0x00);
    }

    [Fact]
    public void Step_WithFX0A_WithHeldKeyOnly_RepeatsSameInstruction()
    {
        var cpu = Chip8TestHelpers.CreateCpuWithProgram(Chip8TestHelpers.WaitForKey(0xA));
        cpu.State.Keys[0x5] = true;

        cpu.Step();

        cpu.State.IsWaitingForKey.Should().BeTrue();
        cpu.State.ProgramCounter.Should().Be((ushort)Chip8State.ProgramStart);
        cpu.State.V[0xA].Should().Be(0x00);
    }

    [Fact]
    public void Step_WithFX0A_WithPendingKeyPress_StoresKeyIndexAndAdvances()
    {
        var cpu = Chip8TestHelpers.CreateCpuWithProgram(Chip8TestHelpers.WaitForKey(0xA));
        cpu.State.EnqueuePendingKeyPress(0x5);

        cpu.Step();

        cpu.State.IsWaitingForKey.Should().BeFalse();
        cpu.State.V[0xA].Should().Be(0x05);
        cpu.State.PendingKeyPressCount.Should().Be(0);
        cpu.State.ProgramCounter.Should().Be((ushort)(Chip8State.ProgramStart + 2));
    }

    [Fact]
    public void Step_WithFX0A_WithMultiplePendingKeyPresses_ConsumesThemInArrivalOrder()
    {
        var cpu = Chip8TestHelpers.CreateCpuWithProgram(
            Chip8TestHelpers.WaitForKey(0xA),
            Chip8TestHelpers.WaitForKey(0xB));
        cpu.State.EnqueuePendingKeyPress(0x5);
        cpu.State.EnqueuePendingKeyPress(0x6);

        cpu.Step();
        cpu.Step();

        cpu.State.V[0xA].Should().Be(0x05);
        cpu.State.V[0xB].Should().Be(0x06);
        cpu.State.PendingKeyPressCount.Should().Be(0);
    }
}
