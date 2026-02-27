namespace Chip8.Core.Tests;

internal static class Chip8TestHelpers
{
    public static byte[] RomBytes(params byte[] bytes) => bytes;

    public static Chip8Cpu CreateCpuWithProgram(params byte[] romBytes)
    {
        var cpu = new Chip8Cpu();
        cpu.LoadRom(romBytes);
        return cpu;
    }

    public static void ExecuteCycles(Chip8Cpu cpu, int cycles)
    {
        for (var i = 0; i < cycles; i++)
        {
            cpu.Step();
        }
    }
}
