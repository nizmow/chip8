using Chip8.Core;
using System;
using System.Linq;
using System.Diagnostics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Chip8.MonoGame;

public class Game1 : Game
{
    private const int PixelScale = 12;
    private const double TimerStepSeconds = 1.0 / LauncherOptions.TimerHz;

    private static readonly (Keys Key, int ChipKey)[] KeyMap =
    [
        (Keys.D1, 0x1), (Keys.D2, 0x2), (Keys.D3, 0x3), (Keys.D4, 0xC),
        (Keys.Q, 0x4), (Keys.W, 0x5), (Keys.E, 0x6), (Keys.R, 0xD),
        (Keys.A, 0x7), (Keys.S, 0x8), (Keys.D, 0x9), (Keys.F, 0xE),
        (Keys.Z, 0xA), (Keys.X, 0x0), (Keys.C, 0xB), (Keys.V, 0xF)
    ];

    private readonly GraphicsDeviceManager _graphics;
    private readonly Chip8Cpu _cpu = new();
    private readonly string? _romPath;
    private readonly double _cpuHz;
    private readonly double _cpuStepSeconds;
    private readonly bool _traceInput;
    private readonly Stopwatch _runTime = Stopwatch.StartNew();
    private SpriteBatch _spriteBatch = null!;
    private Texture2D _pixelTexture = null!;
    private KeyboardState _previousKeyboardState;
    private double _cpuAccumulatorSeconds;
    private double _timerAccumulatorSeconds;
    private bool _isHalted;
    private bool _previousWaitingForKey;

    public Game1(string? romPath = null, double cpuHz = LauncherOptions.DefaultCpuHz, bool traceInput = false)
    {
        _romPath = romPath;
        _cpuHz = cpuHz;
        _cpuStepSeconds = EmulationRuntime.GetCpuStepSeconds(cpuHz);
        _traceInput = traceInput;
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
        IsFixedTimeStep = false;

        _graphics.PreferredBackBufferWidth = Chip8State.DisplayWidth * PixelScale;
        _graphics.PreferredBackBufferHeight = Chip8State.DisplayHeight * PixelScale;
    }

    protected override void Initialize()
    {
        LoadStartupRom();

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _pixelTexture = new Texture2D(GraphicsDevice, 1, 1);
        _pixelTexture.SetData([Color.White]);
    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
        {
            Exit();
        }

        UpdateKeys();

        var elapsedSeconds = gameTime.ElapsedGameTime.TotalSeconds;
        _cpuAccumulatorSeconds += elapsedSeconds;
        _timerAccumulatorSeconds += elapsedSeconds;

        while (_cpuAccumulatorSeconds >= _cpuStepSeconds && !_isHalted)
        {
            if (EmulationRuntime.IsBlockedOnKeyWait(_cpu))
            {
                // FX0A is a blocking wait: don't spin the CPU or build up catch-up work while paused.
                Trace($"blocked waiting for key pc={_cpu.State.ProgramCounter:X3} dt={_cpu.State.DelayTimer:X2} st={_cpu.State.SoundTimer:X2}");
                _cpuAccumulatorSeconds = 0;
                break;
            }

            try
            {
                var pcBefore = _cpu.State.ProgramCounter;
                var opcode = _cpu.Step();
                TraceExecution(pcBefore, opcode);
            }
            catch (InvalidOperationException)
            {
                // Stop execution if we hit an opcode we have not implemented yet.
                _isHalted = true;
            }

            _cpuAccumulatorSeconds -= _cpuStepSeconds;
        }

        while (_timerAccumulatorSeconds >= TimerStepSeconds)
        {
            _cpu.TickTimers();
            _timerAccumulatorSeconds -= TimerStepSeconds;
        }

        TraceWaitStateTransitions();

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);

        _spriteBatch.Begin();
        for (var y = 0; y < Chip8State.DisplayHeight; y++)
        {
            for (var x = 0; x < Chip8State.DisplayWidth; x++)
            {
                var index = (y * Chip8State.DisplayWidth) + x;
                if (!_cpu.State.FrameBuffer[index])
                {
                    continue;
                }

                var destination = new Rectangle(x * PixelScale, y * PixelScale, PixelScale, PixelScale);
                _spriteBatch.Draw(_pixelTexture, destination, Color.LimeGreen);
            }
        }
        _spriteBatch.End();

        base.Draw(gameTime);
    }

    private void LoadStartupRom()
    {
        var romName = RomBootstrap.LoadStartupRom(_cpu, _romPath);
        _isHalted = false;
        _previousWaitingForKey = _cpu.State.IsWaitingForKey;
        Window.Title = $"CHIP-8 - {romName} @ {_cpuHz:0} Hz";
        Console.WriteLine($"Loaded ROM: {romName} (CPU {_cpuHz:0} Hz)");
    }

    private void UpdateKeys()
    {
        var keyboard = Keyboard.GetState();
        Array.Clear(_cpu.State.Keys);

        foreach (var (key, chipKey) in KeyMap)
        {
            var isDown = keyboard.IsKeyDown(key);
            var wasDown = _previousKeyboardState.IsKeyDown(key);
            if (isDown)
            {
                _cpu.State.Keys[chipKey] = true;
                if (!wasDown)
                {
                    _cpu.State.EnqueuePendingKeyPress((byte)chipKey);
                    Trace($"keydown host={key} chip={chipKey:X1} pending={FormatPendingKeys()} waiting={_cpu.State.IsWaitingForKey} pc={_cpu.State.ProgramCounter:X3}");
                }
            }
            else if (wasDown)
            {
                Trace($"keyup host={key} chip={chipKey:X1} waiting={_cpu.State.IsWaitingForKey} pc={_cpu.State.ProgramCounter:X3}");
            }
        }

        _previousKeyboardState = keyboard;
    }

    private void TraceExecution(ushort pcBefore, ushort opcode)
    {
        if (!_traceInput)
        {
            return;
        }

        var opcodeTail = opcode & 0x00FF;
        if (opcodeTail == 0x0A && (opcode & 0xF000) == 0xF000)
        {
            Trace(
                $"exec pc={pcBefore:X3} opcode={opcode:X4} pcNow={_cpu.State.ProgramCounter:X3} waiting={_cpu.State.IsWaitingForKey} pending={FormatPendingKeys()} dt={_cpu.State.DelayTimer:X2} st={_cpu.State.SoundTimer:X2}");
            return;
        }

        if ((opcodeTail == 0x9E || opcodeTail == 0xA1) && (opcode & 0xF000) == 0xE000)
        {
            var x = (opcode & 0x0F00) >> 8;
            var keyIndex = _cpu.State.V[x];
            var keyState = keyIndex < Chip8State.KeyCount && _cpu.State.Keys[keyIndex];
            Trace(
                $"exec pc={pcBefore:X3} opcode={opcode:X4} vx=V{x:X1} value={keyIndex:X2} keyDown={keyState} keys=[{FormatPressedKeys()}] pcNow={_cpu.State.ProgramCounter:X3}");
        }
    }

    private void TraceWaitStateTransitions()
    {
        if (!_traceInput)
        {
            return;
        }

        if (_cpu.State.IsWaitingForKey == _previousWaitingForKey)
        {
            return;
        }

        var stateText = _cpu.State.IsWaitingForKey ? "enter-wait" : "exit-wait";
        Trace(
            $"{stateText} pc={_cpu.State.ProgramCounter:X3} pending={FormatPendingKeys()} dt={_cpu.State.DelayTimer:X2} st={_cpu.State.SoundTimer:X2}");
        _previousWaitingForKey = _cpu.State.IsWaitingForKey;
    }

    private string FormatPendingKeys()
    {
        var firstPending = _cpu.State.PeekPendingKeyPress();
        if (firstPending is null)
        {
            return "-";
        }

        return $"{firstPending.Value:X1}({_cpu.State.PendingKeyPressCount})";
    }

    private string FormatPressedKeys()
    {
        var pressedKeys = KeyMap
            .Where(mapping => _cpu.State.Keys[mapping.ChipKey])
            .Select(mapping => mapping.ChipKey.ToString("X1"))
            .ToArray();

        return pressedKeys.Length == 0 ? "-" : string.Join(string.Empty, pressedKeys);
    }

    private void Trace(string message)
    {
        if (!_traceInput)
        {
            return;
        }

        Console.WriteLine($"[{_runTime.Elapsed.TotalSeconds,7:0.000}s] {message}");
    }
}
