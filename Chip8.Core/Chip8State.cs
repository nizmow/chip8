namespace Chip8.Core;

public sealed class Chip8State
{
    public const int MemorySize = 4096;
    public const int ProgramStart = 0x200;
    public const int DisplayWidth = 64;
    public const int DisplayHeight = 32;
    public const int StackSize = 16;
    public const int RegisterCount = 16;
    public const int KeyCount = 16;

    public byte[] V { get; } = new byte[RegisterCount];
    public byte[] Memory { get; } = new byte[MemorySize];
    public ushort[] Stack { get; } = new ushort[StackSize];
    public bool[] Keys { get; } = new bool[KeyCount];
    public bool[] FrameBuffer { get; } = new bool[DisplayWidth * DisplayHeight];

    public ushort I { get; set; }
    public ushort ProgramCounter { get; set; }
    public byte StackPointer { get; set; }
    public byte DelayTimer { get; set; }
    public byte SoundTimer { get; set; }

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
    }
}
