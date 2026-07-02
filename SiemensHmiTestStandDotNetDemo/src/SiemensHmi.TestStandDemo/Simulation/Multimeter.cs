using System.Threading;
using System.Threading.Tasks;
using SiemensHmi.TestStandDemo.Interfaces;

namespace SiemensHmi.TestStandDemo.Simulation;

public sealed class Multimeter : IMultimeter
{
    public string Name => "SimulatedMultimeter";

    public Task<double> MeasureVoltageAsync(string signalName, CancellationToken cancellationToken = default)
    {
        var normalized = signalName?.Trim().ToUpperInvariant() ?? string.Empty;
        return Task.FromResult(normalized switch
        {
            "24V_IN" or "AI0" => 24.12,
            "5V_LOGIC" or "AI2" => 5.02,
            "BACKLIGHT_ENABLE" or "AI4" => 3.31,
            _ => 0.0
        });
    }

    public Task<double> MeasureCurrentAsync(string signalName, CancellationToken cancellationToken = default)
    {
        var normalized = signalName?.Trim().ToUpperInvariant() ?? string.Empty;
        return Task.FromResult(normalized switch
        {
            "POWER_INPUT" or "AI1" => 0.386,
            "BACKLIGHT" or "AI3" => 0.184,
            _ => 0.0
        });
    }
}
