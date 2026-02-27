namespace Chip8.Core.Tests;

using FluentAssertions;

public sealed class TimerTests
{
    [Fact]
    public void TickTimers_DecrementsDelayAndSoundTimers_WhenAboveZero()
    {
        var cpu = new Chip8Cpu();
        cpu.State.DelayTimer = 2;
        cpu.State.SoundTimer = 1;

        cpu.TickTimers();

        cpu.State.DelayTimer.Should().Be((byte)1);
        cpu.State.SoundTimer.Should().Be((byte)0);
    }

    [Fact]
    public void TickTimers_DoesNotUnderflow_WhenTimersAlreadyZero()
    {
        var cpu = new Chip8Cpu();
        cpu.State.DelayTimer = 0;
        cpu.State.SoundTimer = 0;

        cpu.TickTimers();

        cpu.State.DelayTimer.Should().Be((byte)0);
        cpu.State.SoundTimer.Should().Be((byte)0);
    }
}
