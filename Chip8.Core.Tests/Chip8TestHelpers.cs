namespace Chip8.Core.Tests;

internal static class Chip8TestHelpers
{
    public static byte[] RomBytes(params byte[] bytes) => bytes;

    public static byte[] Op(ushort opcode) =>
    [
        (byte)(opcode >> 8),
        (byte)(opcode & 0x00FF)
    ];

    public static byte[] Program(params ushort[] opcodes) =>
        opcodes.SelectMany(Op).ToArray();

    public static ushort ClearScreen() => 0x00E0;
    public static ushort Return() => 0x00EE;
    public static ushort Jump(ushort address) => (ushort)(0x1000 | (address & 0x0FFF));
    public static ushort Call(ushort address) => (ushort)(0x2000 | (address & 0x0FFF));
    public static ushort SkipIfEqual(int register, byte value) => (ushort)(0x3000 | ((register & 0xF) << 8) | value);
    public static ushort SkipIfNotEqual(int register, byte value) => (ushort)(0x4000 | ((register & 0xF) << 8) | value);
    public static ushort SkipIfRegistersEqual(int leftRegister, int rightRegister) =>
        (ushort)(0x5000 | ((leftRegister & 0xF) << 8) | ((rightRegister & 0xF) << 4));
    public static ushort SkipIfRegistersNotEqual(int leftRegister, int rightRegister) =>
        (ushort)(0x9000 | ((leftRegister & 0xF) << 8) | ((rightRegister & 0xF) << 4));
    public static ushort SetV(int register, byte value) => (ushort)(0x6000 | ((register & 0xF) << 8) | value);
    public static ushort AddV(int register, byte value) => (ushort)(0x7000 | ((register & 0xF) << 8) | value);
    public static ushort SetVFromV(int targetRegister, int sourceRegister) =>
        (ushort)(0x8000 | ((targetRegister & 0xF) << 8) | ((sourceRegister & 0xF) << 4));
    public static ushort OrV(int targetRegister, int sourceRegister) =>
        (ushort)(0x8001 | ((targetRegister & 0xF) << 8) | ((sourceRegister & 0xF) << 4));
    public static ushort AndV(int targetRegister, int sourceRegister) =>
        (ushort)(0x8002 | ((targetRegister & 0xF) << 8) | ((sourceRegister & 0xF) << 4));
    public static ushort XorV(int targetRegister, int sourceRegister) =>
        (ushort)(0x8003 | ((targetRegister & 0xF) << 8) | ((sourceRegister & 0xF) << 4));
    public static ushort AddVWithCarry(int targetRegister, int sourceRegister) =>
        (ushort)(0x8004 | ((targetRegister & 0xF) << 8) | ((sourceRegister & 0xF) << 4));
    public static ushort SubtractV(int targetRegister, int sourceRegister) =>
        (ushort)(0x8005 | ((targetRegister & 0xF) << 8) | ((sourceRegister & 0xF) << 4));
    public static ushort ShiftRightV(int targetRegister, int sourceRegister) =>
        (ushort)(0x8006 | ((targetRegister & 0xF) << 8) | ((sourceRegister & 0xF) << 4));
    public static ushort ReverseSubtractV(int targetRegister, int sourceRegister) =>
        (ushort)(0x8007 | ((targetRegister & 0xF) << 8) | ((sourceRegister & 0xF) << 4));
    public static ushort ShiftLeftV(int targetRegister, int sourceRegister) =>
        (ushort)(0x800E | ((targetRegister & 0xF) << 8) | ((sourceRegister & 0xF) << 4));
    public static ushort SetI(ushort address) => (ushort)(0xA000 | (address & 0x0FFF));
    public static ushort SkipIfKeyPressed(int register) => (ushort)(0xE09E | ((register & 0xF) << 8));
    public static ushort SkipIfKeyNotPressed(int register) => (ushort)(0xE0A1 | ((register & 0xF) << 8));
    public static ushort GetDelayTimer(int register) => (ushort)(0xF007 | ((register & 0xF) << 8));
    public static ushort WaitForKey(int register) => (ushort)(0xF00A | ((register & 0xF) << 8));
    public static ushort SetDelayTimer(int register) => (ushort)(0xF015 | ((register & 0xF) << 8));
    public static ushort SetSoundTimer(int register) => (ushort)(0xF018 | ((register & 0xF) << 8));
    public static ushort AddI(int register) => (ushort)(0xF01E | ((register & 0xF) << 8));
    public static ushort StoreBcd(int register) => (ushort)(0xF033 | ((register & 0xF) << 8));
    public static ushort StoreRegisters(int register) => (ushort)(0xF055 | ((register & 0xF) << 8));
    public static ushort LoadRegisters(int register) => (ushort)(0xF065 | ((register & 0xF) << 8));
    public static ushort Draw(int xRegister, int yRegister, int height) =>
        (ushort)(0xD000 | ((xRegister & 0xF) << 8) | ((yRegister & 0xF) << 4) | (height & 0xF));

    public static Chip8Cpu CreateCpuWithProgram(params byte[] romBytes)
    {
        var cpu = new Chip8Cpu();
        cpu.LoadRom(romBytes);
        return cpu;
    }

    public static Chip8Cpu CreateCpuWithProgram(params ushort[] opcodes) =>
        CreateCpuWithProgram(Program(opcodes));

    public static void ExecuteCycles(Chip8Cpu cpu, int cycles)
    {
        for (var i = 0; i < cycles; i++)
        {
            cpu.Step();
        }
    }
}
