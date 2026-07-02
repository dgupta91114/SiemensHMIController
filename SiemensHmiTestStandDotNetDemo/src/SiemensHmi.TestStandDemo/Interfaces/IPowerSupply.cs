using System.Threading;
using System.Threading.Tasks;

namespace SiemensHmi.TestStandDemo.Interfaces;

public interface IPowerSupply : IInstrument
{
    Task<double> ApplyAsync(double volts, double currentLimitAmps, CancellationToken cancellationToken = default);
    Task DisableAsync(CancellationToken cancellationToken = default);
    bool IsEnabled { get; }
}
