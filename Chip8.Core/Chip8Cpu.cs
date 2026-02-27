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

        // CHIP-8 interpreters reserve lower memory; execution starts at 0x200.
        romBytes.CopyTo(State.Memory.AsSpan(Chip8State.ProgramStart));
    }

    public ushort Step()
    {
        // Every CHIP-8 instruction is 2 bytes, big-endian.
        var pc = State.ProgramCounter;
        var opcode = (ushort)((State.Memory[pc] << 8) | State.Memory[pc + 1]);
        State.ProgramCounter += 2;

        // Decode and execute one opcode.
        Execute(opcode, pc);
        return opcode;
    }

    private void Execute(ushort opcode, ushort originalPc)
    {
        switch (opcode & 0xF000)
        {
            case 0x0000:
                if (opcode == 0x00E0)
                {
                    // 00E0: clear the display.
                    Array.Clear(State.FrameBuffer);
                    return;
                }

                break;

            case 0x6000:
            {
                // 6XNN: set register VX to immediate byte NN.
                var x = (opcode & 0x0F00) >> 8;
                var nn = (byte)(opcode & 0x00FF);
                State.V[x] = nn;
                return;
            }

            case 0x1000:
                // 1NNN: jump to address NNN.
                State.ProgramCounter = (ushort)(opcode & 0x0FFF);
                return;

            case 0x7000:
            {
                // 7XNN: add immediate byte NN to VX (wrapping on overflow).
                var x = (opcode & 0x0F00) >> 8;
                var nn = (byte)(opcode & 0x00FF);
                State.V[x] += nn;
                return;
            }

            case 0xA000:
                // ANNN: set I to address NNN.
                State.I = (ushort)(opcode & 0x0FFF);
                return;
        }

        throw new InvalidOperationException(
            $"Unknown or unimplemented opcode: 0x{opcode:X4} at PC 0x{originalPc:X3}.");
    }
}
