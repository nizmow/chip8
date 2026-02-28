namespace Chip8.Core.Tests;

using FluentAssertions;

public sealed class ArithmeticLogicTests
{
    [Fact]
    public void Step_With8Xy0_CopiesVyIntoVx()
    {
        var cpu = Chip8TestHelpers.CreateCpuWithProgram(Chip8TestHelpers.SetVFromV(0xA, 0xB));
        cpu.State.V[0xA] = 0x00;
        cpu.State.V[0xB] = 0x7F;

        var opcode = cpu.Step();

        opcode.Should().Be(0x8AB0);
        cpu.State.V[0xA].Should().Be(0x7F);
    }

    [Fact]
    public void Step_With8Xy1_PerformsBitwiseOr()
    {
        var cpu = Chip8TestHelpers.CreateCpuWithProgram(Chip8TestHelpers.OrV(0xA, 0xB));
        cpu.State.V[0xA] = 0b1010_0000;
        cpu.State.V[0xB] = 0b0000_1010;

        var opcode = cpu.Step();

        opcode.Should().Be(0x8AB1);
        cpu.State.V[0xA].Should().Be(0b1010_1010);
    }

    [Fact]
    public void Step_With8Xy2_PerformsBitwiseAnd()
    {
        var cpu = Chip8TestHelpers.CreateCpuWithProgram(Chip8TestHelpers.AndV(0xA, 0xB));
        cpu.State.V[0xA] = 0b1010_1111;
        cpu.State.V[0xB] = 0b1111_0000;

        cpu.Step();

        cpu.State.V[0xA].Should().Be(0b1010_0000);
    }

    [Fact]
    public void Step_With8Xy3_PerformsBitwiseXor()
    {
        var cpu = Chip8TestHelpers.CreateCpuWithProgram(Chip8TestHelpers.XorV(0xA, 0xB));
        cpu.State.V[0xA] = 0b1010_1111;
        cpu.State.V[0xB] = 0b1111_0000;

        cpu.Step();

        cpu.State.V[0xA].Should().Be(0b0101_1111);
    }

    [Fact]
    public void Step_With8Xy4_AddsRegistersAndClearsCarryWhenNoOverflow()
    {
        var cpu = Chip8TestHelpers.CreateCpuWithProgram(Chip8TestHelpers.AddVWithCarry(0xA, 0xB));
        cpu.State.V[0xA] = 0x10;
        cpu.State.V[0xB] = 0x20;
        cpu.State.V[0xF] = 0xFF;

        cpu.Step();

        cpu.State.V[0xA].Should().Be(0x30);
        cpu.State.V[0xF].Should().Be(0x00);
    }

    [Fact]
    public void Step_With8Xy4_AddsRegistersAndSetsCarryOnOverflow()
    {
        var cpu = Chip8TestHelpers.CreateCpuWithProgram(Chip8TestHelpers.AddVWithCarry(0xA, 0xB));
        cpu.State.V[0xA] = 0xF0;
        cpu.State.V[0xB] = 0x30;

        cpu.Step();

        cpu.State.V[0xA].Should().Be(0x20);
        cpu.State.V[0xF].Should().Be(0x01);
    }

    [Fact]
    public void Step_With8Xy5_SubtractsVyFromVx_AndSetsNoBorrowFlag()
    {
        var cpu = Chip8TestHelpers.CreateCpuWithProgram(Chip8TestHelpers.SubtractV(0xA, 0xB));
        cpu.State.V[0xA] = 0x30;
        cpu.State.V[0xB] = 0x10;

        cpu.Step();

        cpu.State.V[0xA].Should().Be(0x20);
        cpu.State.V[0xF].Should().Be(0x01);
    }

    [Fact]
    public void Step_With8Xy5_SubtractsVyFromVx_AndClearsFlagOnBorrow()
    {
        var cpu = Chip8TestHelpers.CreateCpuWithProgram(Chip8TestHelpers.SubtractV(0xA, 0xB));
        cpu.State.V[0xA] = 0x10;
        cpu.State.V[0xB] = 0x30;

        cpu.Step();

        cpu.State.V[0xA].Should().Be(0xE0);
        cpu.State.V[0xF].Should().Be(0x00);
    }

    [Fact]
    public void Step_With8Xy6_ShiftsVxRight_AndStoresLeastSignificantBitInVf()
    {
        var cpu = Chip8TestHelpers.CreateCpuWithProgram(Chip8TestHelpers.ShiftRightV(0xA, 0xB));
        cpu.State.V[0xA] = 0b0000_0101;

        cpu.Step();

        cpu.State.V[0xA].Should().Be(0b0000_0010);
        cpu.State.V[0xF].Should().Be(0x01);
    }

    [Fact]
    public void Step_With8Xy7_SetsVxToVyMinusVx_AndSetsNoBorrowFlag()
    {
        var cpu = Chip8TestHelpers.CreateCpuWithProgram(Chip8TestHelpers.ReverseSubtractV(0xA, 0xB));
        cpu.State.V[0xA] = 0x10;
        cpu.State.V[0xB] = 0x30;

        cpu.Step();

        cpu.State.V[0xA].Should().Be(0x20);
        cpu.State.V[0xF].Should().Be(0x01);
    }

    [Fact]
    public void Step_With8XyE_ShiftsVxLeft_AndStoresMostSignificantBitInVf()
    {
        var cpu = Chip8TestHelpers.CreateCpuWithProgram(Chip8TestHelpers.ShiftLeftV(0xA, 0xB));
        cpu.State.V[0xA] = 0b1000_0001;

        cpu.Step();

        cpu.State.V[0xA].Should().Be(0b0000_0010);
        cpu.State.V[0xF].Should().Be(0x01);
    }
}
