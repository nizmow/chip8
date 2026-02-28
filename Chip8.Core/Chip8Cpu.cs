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
        switch (opcode & 0xF000)
        {
            case 0x0000:
                if (opcode == 0x00E0)
                {
                    // 00E0: clear the display.
                    Array.Clear(State.FrameBuffer);
                    return;
                }

                if (opcode == 0x00EE)
                {
                    // 00EE: return from subroutine using the last address pushed by 2NNN.
                    State.ProgramCounter = PopStack();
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

            case 0x2000:
                // 2NNN: call subroutine at NNN, pushing the next instruction address onto the stack.
                PushStack(State.ProgramCounter);
                State.ProgramCounter = (ushort)(opcode & 0x0FFF);
                return;

            case 0x3000:
            {
                // 3XNN: skip next instruction if VX equals NN.
                var x = (opcode & 0x0F00) >> 8;
                var nn = (byte)(opcode & 0x00FF);
                if (State.V[x] == nn)
                {
                    State.ProgramCounter += 2;
                }

                return;
            }

            case 0x4000:
            {
                // 4XNN: skip next instruction if VX does not equal NN.
                var x = (opcode & 0x0F00) >> 8;
                var nn = (byte)(opcode & 0x00FF);
                if (State.V[x] != nn)
                {
                    State.ProgramCounter += 2;
                }

                return;
            }

            case 0x5000:
            {
                // 5XY0: skip next instruction if VX equals VY.
                var x = (opcode & 0x0F00) >> 8;
                var y = (opcode & 0x00F0) >> 4;
                if ((opcode & 0x000F) != 0)
                {
                    break;
                }

                if (State.V[x] == State.V[y])
                {
                    State.ProgramCounter += 2;
                }

                return;
            }

            case 0x7000:
            {
                // 7XNN: add immediate byte NN to VX (wrapping on overflow).
                var x = (opcode & 0x0F00) >> 8;
                var nn = (byte)(opcode & 0x00FF);
                State.V[x] += nn;
                return;
            }

            case 0x8000:
            {
                var x = (opcode & 0x0F00) >> 8;
                var y = (opcode & 0x00F0) >> 4;

                switch (opcode & 0x000F)
                {
                    case 0x0:
                        // 8XY0: set VX = VY.
                        State.V[x] = State.V[y];
                        return;

                    case 0x1:
                        // 8XY1: set VX = VX OR VY.
                        State.V[x] |= State.V[y];
                        return;

                    case 0x2:
                        // 8XY2: set VX = VX AND VY.
                        State.V[x] &= State.V[y];
                        return;

                    case 0x3:
                        // 8XY3: set VX = VX XOR VY.
                        State.V[x] ^= State.V[y];
                        return;

                    case 0x4:
                    {
                        // 8XY4: set VX = VX + VY, VF = carry.
                        var sum = State.V[x] + State.V[y];
                        State.V[x] = (byte)sum;
                        State.V[0xF] = sum > byte.MaxValue ? (byte)1 : (byte)0;
                        return;
                    }

                    case 0x5:
                    {
                        // 8XY5: set VX = VX - VY, VF = NOT borrow.
                        State.V[0xF] = State.V[x] >= State.V[y] ? (byte)1 : (byte)0;
                        State.V[x] = (byte)(State.V[x] - State.V[y]);
                        return;
                    }

                    case 0x6:
                    {
                        // 8XY6: shift VX right by 1, VF = least significant bit before shift.
                        State.V[0xF] = (byte)(State.V[x] & 0x1);
                        State.V[x] >>= 1;
                        return;
                    }

                    case 0x7:
                    {
                        // 8XY7: set VX = VY - VX, VF = NOT borrow.
                        State.V[0xF] = State.V[y] >= State.V[x] ? (byte)1 : (byte)0;
                        State.V[x] = (byte)(State.V[y] - State.V[x]);
                        return;
                    }

                    case 0xE:
                    {
                        // 8XYE: shift VX left by 1, VF = most significant bit before shift.
                        State.V[0xF] = (byte)((State.V[x] & 0b1000_0000) >> 7);
                        State.V[x] <<= 1;
                        return;
                    }
                }

                break;
            }

            case 0x9000:
            {
                // 9XY0: skip next instruction if VX does not equal VY.
                var x = (opcode & 0x0F00) >> 8;
                var y = (opcode & 0x00F0) >> 4;
                if ((opcode & 0x000F) != 0)
                {
                    break;
                }

                if (State.V[x] != State.V[y])
                {
                    State.ProgramCounter += 2;
                }

                return;
            }

            case 0xA000:
                // ANNN: set I to address NNN.
                State.I = (ushort)(opcode & 0x0FFF);
                return;

            case 0xD000:
            {
                // DXYN: draw N-byte sprite at (VX, VY) using XOR; VF is set on pixel collision.
                var xRegister = (opcode & 0x0F00) >> 8;
                var yRegister = (opcode & 0x00F0) >> 4;
                var height = opcode & 0x000F;
                var xStart = State.V[xRegister];
                var yStart = State.V[yRegister];
                var collision = false;

                // Each sprite row is a byte in memory starting at I.
                for (var row = 0; row < height; row++)
                {
                    var spriteRow = State.Memory[State.I + row];
                    // Vertical wrap to keep drawing inside 64x32 bounds.
                    var y = (yStart + row) % Chip8State.DisplayHeight;

                    // Process 8 bits left-to-right (MSB first) in this sprite row byte.
                    for (var bit = 0; bit < 8; bit++)
                    {
                        var spritePixelOn = (spriteRow & (0b1000_0000 >> bit)) != 0;
                        // Sprite bit 0 means "transparent": leave framebuffer pixel unchanged.
                        if (!spritePixelOn)
                        {
                            continue;
                        }

                        // Horizontal wrap to keep drawing inside 64x32 bounds.
                        var x = (xStart + bit) % Chip8State.DisplayWidth;
                        var pixelIndex = y * Chip8State.DisplayWidth + x;

                        // Collision means we are about to flip an existing lit pixel off.
                        if (State.FrameBuffer[pixelIndex])
                        {
                            collision = true;
                        }

                        // CHIP-8 drawing is XOR-based, enabling sprite erasing by redraw.
                        State.FrameBuffer[pixelIndex] ^= true;
                    }
                }

                // VF is the collision flag for DXYN.
                State.V[0xF] = collision ? (byte)1 : (byte)0;
                return;
            }

            case 0xE000:
            {
                var x = (opcode & 0x0F00) >> 8;
                var key = State.V[x];
                if (key >= Chip8State.KeyCount)
                {
                    throw new InvalidOperationException($"Invalid key index in VX: 0x{key:X2}.");
                }

                switch (opcode & 0x00FF)
                {
                    case 0x9E:
                        // EX9E: skip next instruction if key stored in VX is pressed.
                        if (State.Keys[key])
                        {
                            State.ProgramCounter += 2;
                        }

                        return;

                    case 0xA1:
                        // EXA1: skip next instruction if key stored in VX is not pressed.
                        if (!State.Keys[key])
                        {
                            State.ProgramCounter += 2;
                        }

                        return;
                }

                break;
            }

            case 0xF000:
            {
                var x = (opcode & 0x0F00) >> 8;

                switch (opcode & 0x00FF)
                {
                    case 0x07:
                        // FX07: set VX = delay timer.
                        State.V[x] = State.DelayTimer;
                        return;

                    case 0x0A:
                    {
                        // FX0A: block until a key press has been latched, then store its key index in VX.
                        if (State.PendingKeyPress is byte keyIndex)
                        {
                            State.V[x] = keyIndex;
                            State.PendingKeyPress = null;
                            State.IsWaitingForKey = false;
                            return;
                        }

                        // Rewind PC so the same instruction is retried next cycle.
                        State.IsWaitingForKey = true;
                        State.ProgramCounter = originalPc;
                        return;
                    }

                    case 0x15:
                        // FX15: set delay timer = VX.
                        State.DelayTimer = State.V[x];
                        return;

                    case 0x18:
                        // FX18: set sound timer = VX.
                        State.SoundTimer = State.V[x];
                        return;

                    case 0x1E:
                        // FX1E: set I = I + VX.
                        State.I += State.V[x];
                        return;

                    case 0x33:
                    {
                        // FX33: store binary-coded decimal digits of VX at I, I+1, and I+2.
                        var value = State.V[x];
                        State.Memory[State.I] = (byte)(value / 100);
                        State.Memory[State.I + 1] = (byte)((value / 10) % 10);
                        State.Memory[State.I + 2] = (byte)(value % 10);
                        return;
                    }

                    case 0x55:
                        // FX55: store V0 through VX into memory starting at I.
                        for (var register = 0; register <= x; register++)
                        {
                            State.Memory[State.I + register] = State.V[register];
                        }

                        return;

                    case 0x65:
                        // FX65: load V0 through VX from memory starting at I.
                        for (var register = 0; register <= x; register++)
                        {
                            State.V[register] = State.Memory[State.I + register];
                        }

                        return;
                }

                break;
            }
        }

        throw new InvalidOperationException(
            $"Unknown or unimplemented opcode: 0x{opcode:X4} at PC 0x{originalPc:X3}.");
    }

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
