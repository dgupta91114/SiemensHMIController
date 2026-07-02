using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SiemensHmi.TestStandDemo.Interfaces;

namespace SiemensHmi.TestStandDemo.Simulation;

public sealed class RelayController : IRelayController
{
    public string Name => "RelayController";

    private readonly Dictionary<int, bool> _states = new();

    public Task SetAsync(int channel, bool closed, CancellationToken cancellationToken = default)
    {
        _states[channel] = closed;
        return Task.CompletedTask;
    }

    public Task<bool> ReadAsync(int channel, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_states.TryGetValue(channel, out var closed) && closed);
    }

    public Task OpenAllAsync(CancellationToken cancellationToken = default)
    {
        foreach (var key in _states.Keys.ToList())
        {
            _states[key] = false;
        }

        return Task.CompletedTask;
    }
}
