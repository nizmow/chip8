using System;
using Chip8.Core;

namespace Chip8.MonoGame;

internal static class EmulationRuntime
{
    public static double GetCpuStepSeconds(double cpuHz)
    {
        return 1.0 / cpuHz;
    }

    public static int GetCyclesPerTimerTick(double cpuHz)
    {
        return Math.Max(1, (int)Math.Round(cpuHz / LauncherOptions.TimerHz));
    }

    public static bool IsBlockedOnKeyWait(Chip8Cpu cpu)
    {
        return cpu.State.IsWaitingForKey && cpu.State.PendingKeyPressCount == 0;
    }
}
