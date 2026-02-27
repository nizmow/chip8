namespace Chip8.Core.Tests;

using FluentAssertions;

public sealed class CpuFetchDecodeExecuteTests
{
    [Fact]
    public void Step_WithUnknownOpcode_ThrowsInvalidOperationException()
    {
        var cpu = Chip8TestHelpers.CreateCpuWithProgram(0x12, 0x34);

        var act = () => cpu.Step();

        act.Should()
            .Throw<InvalidOperationException>()
            .WithMessage("*0x1234*");
        cpu.State.ProgramCounter.Should().Be((ushort)(Chip8State.ProgramStart + 2));
    }
}
