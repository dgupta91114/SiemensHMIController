using System.Threading;
using System.Threading.Tasks;
using SiemensHmi.TestStandDemo.Interfaces;

namespace SiemensHmi.TestStandDemo.Simulation;

public sealed class NetworkInterface : INetworkInterface
{
    public string Name => "SimulatedNetworkInterface";

    public Task<double> PingAsync(string ipAddress, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(string.IsNullOrWhiteSpace(ipAddress) ? double.PositiveInfinity : 3.8);
    }

    public Task<double> CheckTcpPortAsync(string ipAddress, int port, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(ipAddress))
        {
            return Task.FromResult(double.PositiveInfinity);
        }

        return Task.FromResult(port is 80 or 443 or 102 or 4840 ? 5.2 : double.PositiveInfinity);
    }
}
