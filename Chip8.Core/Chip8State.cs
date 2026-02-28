namespace Chip8.Core;

public sealed class Chip8State
{
    // CHIP-8 has 4KB total memory. Programs are conventionally loaded at 0x200.
    public const int MemorySize = 4096;
    public const int ProgramStart = 0x200;
    public const int DisplayWidth = 64;
    public const int DisplayHeight = 32;
    public const int StackSize = 16;
    public const int RegisterCount = 16;
    public const int KeyCount = 16;

    // V0-VF general purpose 8-bit registers (VF is also used as a flag register by some opcodes).
    public byte[] V { get; } = new byte[RegisterCount];
    public byte[] Memory { get; } = new byte[MemorySize];
    public ushort[] Stack { get; } = new ushort[StackSize];
    public bool[] Keys { get; } = new bool[KeyCount];
    // Latched key press used by FX0A so a press can be consumed when the VM reaches the wait opcode.
    public byte? PendingKeyPress { get; set; }
    // Monochrome display stored as 1D buffer of 64x32 pixels.
    public bool[] FrameBuffer { get; } = new bool[DisplayWidth * DisplayHeight];

    public ushort I { get; set; }
    public ushort ProgramCounter { get; set; }
    public byte StackPointer { get; set; }
    public byte DelayTimer { get; set; }
    public byte SoundTimer { get; set; }
    public bool IsWaitingForKey { get; set; }

    public void Reset()
    {
        Array.Clear(V);
        Array.Clear(Memory);
        Array.Clear(Stack);
        Array.Clear(Keys);
        Array.Clear(FrameBuffer);

        I = 0;
        ProgramCounter = ProgramStart;
        StackPointer = 0;
        DelayTimer = 0;
        SoundTimer = 0;
        PendingKeyPress = null;
        IsWaitingForKey = false;
    }
}
