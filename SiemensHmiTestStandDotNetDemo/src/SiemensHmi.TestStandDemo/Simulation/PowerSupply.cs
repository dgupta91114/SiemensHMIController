using System;
using System.Threading;
using System.Threading.Tasks;
using SiemensHmi.TestStandDemo.Interfaces;

namespace SiemensHmi.TestStandDemo.Simulation;

public sealed class PowerSupply : IPowerSupply
{
    public string Name => "SimulatedPowerSupply";

    private bool _enabled;

    public bool IsEnabled => _enabled;

    public Task DisableAsync(CancellationToken cancellationToken = default)
    {
        _enabled = false;
        return Task.CompletedTask;
    }

    public Task<double> ApplyAsync(double volts, double currentLimitAmps, CancellationToken cancellationToken = default)
    {
        _enabled = true;
        var simulatedCurrent = Math.Max(0.05, volts / 62.0);
        var result = Math.Min(simulatedCurrent, currentLimitAmps * 0.8);
        return Task.FromResult(result);
    }
}
