using System.Threading;
using System.Threading.Tasks;
using SiemensHmi.TestStandDemo.Interfaces;

namespace SiemensHmi.TestStandDemo.Simulation;

public sealed class SerialConsole : ISerialConsole
{
    public string Name => "SimulatedSerialConsole";

    public Task<string> QueryAsync(string command, CancellationToken cancellationToken = default)
    {
        var c = command?.Trim().ToUpperInvariant() ?? string.Empty;
        return Task.FromResult(c switch
        {
            "BOOT?" => "BOOT=OK;PRODUCT=SIMATIC-HMI-PANEL;FW=3.1.7",
            "VER?" => "FW=3.1.7;RUNTIME=WINCC-UNIFIED;PN=HMI-CU-070",
            "FAULTS?" => "FAULTS=0;LAST=NONE",
            "CAL?" => "CAL=VALID;DATE=2026-07-01",
            _ => "OK"
        });
    }
}
