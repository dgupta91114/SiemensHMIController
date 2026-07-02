using System.Threading;
using System.Threading.Tasks;
using SiemensHmi.TestStandDemo.Interfaces;

namespace SiemensHmi.TestStandDemo.Simulation;

public sealed class TemperatureController : ITemperatureController
{
    public string Name => "SimulatedTemperatureController";

    public Task<double> ReadTemperatureAsync(string sensorId, CancellationToken cancellationToken = default)
    {
        var id = sensorId?.Trim().ToUpperInvariant() ?? string.Empty;
        return Task.FromResult(id switch
        {
            "CPU" => 42.0,
            "AMBIENT" => 23.5,
            _ => 25.0
        });
    }
}
