using System.Threading;
using System.Threading.Tasks;

namespace SiemensHmi.TestStandDemo.Interfaces;

public interface INetworkInterface : IInstrument
{
    Task<double> PingAsync(string ipAddress, CancellationToken cancellationToken = default);
    Task<double> CheckTcpPortAsync(string ipAddress, int port, CancellationToken cancellationToken = default);
}
