namespace Chip8.Core;

public sealed class Chip8Cpu
{
    private delegate bool OpcodeHandler(ushort opcode, ushort originalPc);

    private readonly OpcodeHandler?[] _primaryHandlers = new OpcodeHandler?[16];
    private readonly OpcodeHandler?[] _zeroFamilyHandlers = new OpcodeHandler?[256];
    private readonly OpcodeHandler?[] _eightFamilyHandlers = new OpcodeHandler?[16];
    private readonly OpcodeHandler?[] _eFamilyHandlers = new OpcodeHandler?[256];
    private readonly OpcodeHandler?[] _fFamilyHandlers = new OpcodeHandler?[256];

    public Chip8State State { get; } = new();

    public Chip8Cpu()
    {
        InitializeDispatchTables();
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

    public void TickTimers()
    {
        // CHIP-8 delay/sound timers tick down at 60 Hz until they reach 0.
        if (State.DelayTimer > 0)
        {
            State.DelayTimer--;
        }

        if (State.SoundTimer > 0)
        {
            State.SoundTimer--;
        }
    }

    private void Execute(ushort opcode, ushort originalPc)
    {
        var primaryHandler = _primaryHandlers[(opcode & 0xF000) >> 12];
        if (primaryHandler is not null && primaryHandler(opcode, originalPc))
        {
            return;
        }

        throw new InvalidOperationException(
            $"Unknown or unimplemented opcode: 0x{opcode:X4} at PC 0x{originalPc:X3}.");
    }

    private void InitializeDispatchTables()
    {
        _primaryHandlers[0x0] = HandleZeroFamily;
        _primaryHandlers[0x1] = HandleJump;
        _primaryHandlers[0x2] = HandleCall;
        _primaryHandlers[0x3] = HandleSkipEqualImmediate;
        _primaryHandlers[0x4] = HandleSkipNotEqualImmediate;
        _primaryHandlers[0x5] = HandleSkipEqualRegisters;
        _primaryHandlers[0x6] = HandleSetImmediate;
        _primaryHandlers[0x7] = HandleAddImmediate;
        _primaryHandlers[0x8] = HandleEightFamily;
        _primaryHandlers[0x9] = HandleSkipNotEqualRegisters;
        _primaryHandlers[0xA] = HandleSetIndex;
        _primaryHandlers[0xD] = HandleDrawSprite;
        _primaryHandlers[0xE] = HandleEFamily;
        _primaryHandlers[0xF] = HandleFFamily;

        _zeroFamilyHandlers[0xE0] = HandleClearScreen;
        _zeroFamilyHandlers[0xEE] = HandleReturn;

        _eightFamilyHandlers[0x0] = HandleSetRegister;
        _eightFamilyHandlers[0x1] = HandleOrRegisters;
        _eightFamilyHandlers[0x2] = HandleAndRegisters;
        _eightFamilyHandlers[0x3] = HandleXorRegisters;
        _eightFamilyHandlers[0x4] = HandleAddRegistersWithCarry;
        _eightFamilyHandlers[0x5] = HandleSubtractRegisters;
        _eightFamilyHandlers[0x6] = HandleShiftRight;
        _eightFamilyHandlers[0x7] = HandleReverseSubtractRegisters;
        _eightFamilyHandlers[0xE] = HandleShiftLeft;

        _eFamilyHandlers[0x9E] = HandleSkipIfKeyPressed;
        _eFamilyHandlers[0xA1] = HandleSkipIfKeyNotPressed;

        _fFamilyHandlers[0x07] = HandleLoadDelayTimer;
        _fFamilyHandlers[0x0A] = HandleWaitForKey;
        _fFamilyHandlers[0x15] = HandleSetDelayTimer;
        _fFamilyHandlers[0x18] = HandleSetSoundTimer;
        _fFamilyHandlers[0x1E] = HandleAddRegisterToIndex;
        _fFamilyHandlers[0x33] = HandleStoreBcd;
        _fFamilyHandlers[0x55] = HandleStoreRegisters;
        _fFamilyHandlers[0x65] = HandleLoadRegisters;
    }

    private bool HandleZeroFamily(ushort opcode, ushort originalPc)
    {
        var handler = _zeroFamilyHandlers[opcode & 0x00FF];
        return handler is not null && handler(opcode, originalPc);
    }

    private bool HandleJump(ushort opcode, ushort _)
    {
        State.ProgramCounter = Nnn(opcode);
        return true;
    }

    private bool HandleCall(ushort opcode, ushort _)
    {
        PushStack(State.ProgramCounter);
        State.ProgramCounter = Nnn(opcode);
        return true;
    }

    private bool HandleSkipEqualImmediate(ushort opcode, ushort _)
    {
        if (State.V[X(opcode)] == Nn(opcode))
        {
            State.ProgramCounter += 2;
        }

        return true;
    }

    private bool HandleSkipNotEqualImmediate(ushort opcode, ushort _)
    {
        if (State.V[X(opcode)] != Nn(opcode))
        {
            State.ProgramCounter += 2;
        }

        return true;
    }

    private bool HandleSkipEqualRegisters(ushort opcode, ushort _)
    {
        if ((opcode & 0x000F) != 0)
        {
            return false;
        }

        if (State.V[X(opcode)] == State.V[Y(opcode)])
        {
            State.ProgramCounter += 2;
        }

        return true;
    }

    private bool HandleSetImmediate(ushort opcode, ushort _)
    {
        State.V[X(opcode)] = Nn(opcode);
        return true;
    }

    private bool HandleAddImmediate(ushort opcode, ushort _)
    {
        State.V[X(opcode)] += Nn(opcode);
        return true;
    }

    private bool HandleEightFamily(ushort opcode, ushort originalPc)
    {
        var handler = _eightFamilyHandlers[opcode & 0x000F];
        return handler is not null && handler(opcode, originalPc);
    }

    private bool HandleSkipNotEqualRegisters(ushort opcode, ushort _)
    {
        if ((opcode & 0x000F) != 0)
        {
            return false;
        }

        if (State.V[X(opcode)] != State.V[Y(opcode)])
        {
            State.ProgramCounter += 2;
        }

        return true;
    }

    private bool HandleSetIndex(ushort opcode, ushort _)
    {
        State.I = Nnn(opcode);
        return true;
    }

    private bool HandleDrawSprite(ushort opcode, ushort _)
    {
        // DXYN: draw N-byte sprite at (VX, VY) using XOR; VF is set on pixel collision.
        var xStart = State.V[X(opcode)];
        var yStart = State.V[Y(opcode)];
        var height = opcode & 0x000F;
        var collision = false;

        // Each sprite row is a byte in memory starting at I.
        for (var row = 0; row < height; row++)
        {
            var spriteRow = State.Memory[State.I + row];
            var y = (yStart + row) % Chip8State.DisplayHeight;

            // Process 8 bits left-to-right (MSB first) in this sprite row byte.
            for (var bit = 0; bit < 8; bit++)
            {
                var spritePixelOn = (spriteRow & (0b1000_0000 >> bit)) != 0;
                if (!spritePixelOn)
                {
                    continue;
                }

                var x = (xStart + bit) % Chip8State.DisplayWidth;
                var pixelIndex = y * Chip8State.DisplayWidth + x;
                if (State.FrameBuffer[pixelIndex])
                {
                    collision = true;
                }

                State.FrameBuffer[pixelIndex] ^= true;
            }
        }

        State.V[0xF] = collision ? (byte)1 : (byte)0;
        return true;
    }

    private bool HandleEFamily(ushort opcode, ushort originalPc)
    {
        var handler = _eFamilyHandlers[opcode & 0x00FF];
        return handler is not null && handler(opcode, originalPc);
    }

    private bool HandleFFamily(ushort opcode, ushort originalPc)
    {
        var handler = _fFamilyHandlers[opcode & 0x00FF];
        return handler is not null && handler(opcode, originalPc);
    }

    private bool HandleClearScreen(ushort _, ushort __)
    {
        Array.Clear(State.FrameBuffer);
        return true;
    }

    private bool HandleReturn(ushort _, ushort __)
    {
        State.ProgramCounter = PopStack();
        return true;
    }

    private bool HandleSetRegister(ushort opcode, ushort _)
    {
        State.V[X(opcode)] = State.V[Y(opcode)];
        return true;
    }

    private bool HandleOrRegisters(ushort opcode, ushort _)
    {
        State.V[X(opcode)] |= State.V[Y(opcode)];
        return true;
    }

    private bool HandleAndRegisters(ushort opcode, ushort _)
    {
        State.V[X(opcode)] &= State.V[Y(opcode)];
        return true;
    }

    private bool HandleXorRegisters(ushort opcode, ushort _)
    {
        State.V[X(opcode)] ^= State.V[Y(opcode)];
        return true;
    }

    private bool HandleAddRegistersWithCarry(ushort opcode, ushort _)
    {
        var x = X(opcode);
        var y = Y(opcode);
        var sum = State.V[x] + State.V[y];
        State.V[x] = (byte)sum;
        State.V[0xF] = sum > byte.MaxValue ? (byte)1 : (byte)0;
        return true;
    }

    private bool HandleSubtractRegisters(ushort opcode, ushort _)
    {
        var x = X(opcode);
        var y = Y(opcode);
        State.V[0xF] = State.V[x] >= State.V[y] ? (byte)1 : (byte)0;
        State.V[x] = (byte)(State.V[x] - State.V[y]);
        return true;
    }

    private bool HandleShiftRight(ushort opcode, ushort _)
    {
        var x = X(opcode);
        State.V[0xF] = (byte)(State.V[x] & 0x1);
        State.V[x] >>= 1;
        return true;
    }

    private bool HandleReverseSubtractRegisters(ushort opcode, ushort _)
    {
        var x = X(opcode);
        var y = Y(opcode);
        State.V[0xF] = State.V[y] >= State.V[x] ? (byte)1 : (byte)0;
        State.V[x] = (byte)(State.V[y] - State.V[x]);
        return true;
    }

    private bool HandleShiftLeft(ushort opcode, ushort _)
    {
        var x = X(opcode);
        State.V[0xF] = (byte)((State.V[x] & 0b1000_0000) >> 7);
        State.V[x] <<= 1;
        return true;
    }

    private bool HandleSkipIfKeyPressed(ushort opcode, ushort _)
    {
        var key = ReadKeyIndex(opcode);
        if (State.Keys[key])
        {
            State.ProgramCounter += 2;
        }

        return true;
    }

    private bool HandleSkipIfKeyNotPressed(ushort opcode, ushort _)
    {
        var key = ReadKeyIndex(opcode);
        if (!State.Keys[key])
        {
            State.ProgramCounter += 2;
        }

        return true;
    }

    private bool HandleLoadDelayTimer(ushort opcode, ushort _)
    {
        State.V[X(opcode)] = State.DelayTimer;
        return true;
    }

    private bool HandleWaitForKey(ushort opcode, ushort originalPc)
    {
        if (State.TryDequeuePendingKeyPress(out var keyIndex))
        {
            State.V[X(opcode)] = keyIndex;
            State.IsWaitingForKey = false;
            return true;
        }

        State.IsWaitingForKey = true;
        State.ProgramCounter = originalPc;
        return true;
    }

    private bool HandleSetDelayTimer(ushort opcode, ushort _)
    {
        State.DelayTimer = State.V[X(opcode)];
        return true;
    }

    private bool HandleSetSoundTimer(ushort opcode, ushort _)
    {
        State.SoundTimer = State.V[X(opcode)];
        return true;
    }

    private bool HandleAddRegisterToIndex(ushort opcode, ushort _)
    {
        State.I += State.V[X(opcode)];
        return true;
    }

    private bool HandleStoreBcd(ushort opcode, ushort _)
    {
        var value = State.V[X(opcode)];
        State.Memory[State.I] = (byte)(value / 100);
        State.Memory[State.I + 1] = (byte)((value / 10) % 10);
        State.Memory[State.I + 2] = (byte)(value % 10);
        return true;
    }

    private bool HandleStoreRegisters(ushort opcode, ushort _)
    {
        var x = X(opcode);
        for (var register = 0; register <= x; register++)
        {
            State.Memory[State.I + register] = State.V[register];
        }

        return true;
    }

    private bool HandleLoadRegisters(ushort opcode, ushort _)
    {
        var x = X(opcode);
        for (var register = 0; register <= x; register++)
        {
            State.V[register] = State.Memory[State.I + register];
        }

        return true;
    }

    private byte ReadKeyIndex(ushort opcode)
    {
        var key = State.V[X(opcode)];
        if (key >= Chip8State.KeyCount)
        {
            throw new InvalidOperationException($"Invalid key index in VX: 0x{key:X2}.");
        }

        return key;
    }

    private static ushort Nnn(ushort opcode) => (ushort)(opcode & 0x0FFF);
    private static byte Nn(ushort opcode) => (byte)(opcode & 0x00FF);
    private static int X(ushort opcode) => (opcode & 0x0F00) >> 8;
    private static int Y(ushort opcode) => (opcode & 0x00F0) >> 4;

    private void PushStack(ushort address)
    {
        if (State.StackPointer >= Chip8State.StackSize)
        {
            throw new InvalidOperationException("Stack overflow.");
        }

        State.Stack[State.StackPointer] = address;
        State.StackPointer++;
    }

    private ushort PopStack()
    {
        if (State.StackPointer == 0)
        {
            throw new InvalidOperationException("Stack underflow.");
        }

        State.StackPointer--;
        return State.Stack[State.StackPointer];
    }
}
