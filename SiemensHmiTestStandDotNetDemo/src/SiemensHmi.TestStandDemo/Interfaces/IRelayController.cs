using System.Threading;
using System.Threading.Tasks;

namespace SiemensHmi.TestStandDemo.Interfaces;

public interface IRelayController : IInstrument
{
    Task SetAsync(int channel, bool closed, CancellationToken cancellationToken = default);
    Task<bool> ReadAsync(int channel, CancellationToken cancellationToken = default);
    Task OpenAllAsync(CancellationToken cancellationToken = default);
}
