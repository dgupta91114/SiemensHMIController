using System.Threading;
using System.Threading.Tasks;

namespace SiemensHmi.TestStandDemo.Interfaces;

public interface IMultimeter : IInstrument
{
    Task<double> MeasureVoltageAsync(string signalName, CancellationToken cancellationToken = default);
    Task<double> MeasureCurrentAsync(string signalName, CancellationToken cancellationToken = default);
}
