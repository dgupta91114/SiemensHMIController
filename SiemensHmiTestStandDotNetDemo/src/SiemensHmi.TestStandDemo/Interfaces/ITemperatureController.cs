using System.Threading;
using System.Threading.Tasks;

namespace SiemensHmi.TestStandDemo.Interfaces;

public interface ITemperatureController : IInstrument
{
    Task<double> ReadTemperatureAsync(string sensorId, CancellationToken cancellationToken = default);
}
