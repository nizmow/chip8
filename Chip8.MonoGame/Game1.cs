using Chip8.Core;
using System;
using System.IO;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Chip8.MonoGame;

public class Game1 : Game
{
    private const int PixelScale = 12;
    private const double CpuHz = 600.0;
    private const double TimerHz = 60.0;
    private const double CpuStepSeconds = 1.0 / CpuHz;
    private const double TimerStepSeconds = 1.0 / TimerHz;

    private static readonly (Keys Key, int ChipKey)[] KeyMap =
    [
        (Keys.D1, 0x1), (Keys.D2, 0x2), (Keys.D3, 0x3), (Keys.D4, 0xC),
        (Keys.Q, 0x4), (Keys.W, 0x5), (Keys.E, 0x6), (Keys.R, 0xD),
        (Keys.A, 0x7), (Keys.S, 0x8), (Keys.D, 0x9), (Keys.F, 0xE),
        (Keys.Z, 0xA), (Keys.X, 0x0), (Keys.C, 0xB), (Keys.V, 0xF)
    ];

    private readonly GraphicsDeviceManager _graphics;
    private readonly Chip8Cpu _cpu = new();
    private SpriteBatch _spriteBatch = null!;
    private Texture2D _pixelTexture = null!;
    private double _cpuAccumulatorSeconds;
    private double _timerAccumulatorSeconds;
    private bool _isHalted;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;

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

        while (_cpuAccumulatorSeconds >= CpuStepSeconds && !_isHalted)
        {
            try
            {
                _cpu.Step();
            }
            catch (InvalidOperationException)
            {
                // Stop execution if we hit an opcode we have not implemented yet.
                _isHalted = true;
            }

            _cpuAccumulatorSeconds -= CpuStepSeconds;
        }

        while (_timerAccumulatorSeconds >= TimerStepSeconds)
        {
            _cpu.TickTimers();
            _timerAccumulatorSeconds -= TimerStepSeconds;
        }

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
        if (TryLoadRomFromRomsDirectory(out var romBytes))
        {
            _cpu.Reset();
            _cpu.LoadRom(romBytes);
            _isHalted = false;
            return;
        }

        LoadInlineDemoRom();
    }

    private void LoadInlineDemoRom()
    {
        // Clear screen, set I, set coordinates, draw 5-row sprite, then idle forever.
        byte[] program =
        [
            0x00, 0xE0,
            0xA3, 0x00,
            0x60, 0x08,
            0x61, 0x06,
            0xD0, 0x15,
            0x12, 0x0A
        ];

        _cpu.Reset();
        _cpu.LoadRom(program);
        _isHalted = false;

        // A simple "0" glyph at I=0x300.
        _cpu.State.Memory[0x300] = 0xF0;
        _cpu.State.Memory[0x301] = 0x90;
        _cpu.State.Memory[0x302] = 0x90;
        _cpu.State.Memory[0x303] = 0x90;
        _cpu.State.Memory[0x304] = 0xF0;
    }

    private void UpdateKeys()
    {
        var keyboard = Keyboard.GetState();
        Array.Clear(_cpu.State.Keys);

        foreach (var (key, chipKey) in KeyMap)
        {
            if (keyboard.IsKeyDown(key))
            {
                _cpu.State.Keys[chipKey] = true;
            }
        }
    }

    private static bool TryLoadRomFromRomsDirectory(out byte[] romBytes)
    {
        var baseDirectory = AppContext.BaseDirectory;
        var candidateDirectories = new[]
        {
            Path.Combine(baseDirectory, "roms"),
            Path.GetFullPath(Path.Combine(baseDirectory, "..", "..", "..", "..", "roms"))
        };

        var patterns = new[] { "*.ch8", "*.rom", "*.bin" };
        foreach (var directory in candidateDirectories)
        {
            if (!Directory.Exists(directory))
            {
                continue;
            }

            foreach (var pattern in patterns)
            {
                var firstMatch = Directory
                    .GetFiles(directory, pattern)
                    .OrderBy(path => path, StringComparer.OrdinalIgnoreCase)
                    .FirstOrDefault();

                if (firstMatch is not null)
                {
                    romBytes = File.ReadAllBytes(firstMatch);
                    return true;
                }
            }
        }

        romBytes = [];
        return false;
    }
}
