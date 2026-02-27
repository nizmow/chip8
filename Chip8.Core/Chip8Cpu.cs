namespace Chip8.Core;

public sealed class Chip8Cpu
{
    public Chip8State State { get; } = new();

    public Chip8Cpu()
    {
        Reset();
    }

    public void Reset()
    {
        State.Reset();
    }

    public void LoadRom(ReadOnlySpan<byte> romBytes)
    {
        if (romBytes.Length > Chip8State.MemorySize - Chip8State.ProgramStart)
        {
            throw new ArgumentException("ROM is too large for CHIP-8 memory.", nameof(romBytes));
        }

        romBytes.CopyTo(State.Memory.AsSpan(Chip8State.ProgramStart));
    }

    public ushort Step()
    {
        var pc = State.ProgramCounter;
        var opcode = (ushort)((State.Memory[pc] << 8) | State.Memory[pc + 1]);
        State.ProgramCounter += 2;
        return opcode;
    }
}
