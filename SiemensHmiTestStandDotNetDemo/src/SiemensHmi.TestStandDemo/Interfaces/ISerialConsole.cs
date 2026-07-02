using System.Threading;
using System.Threading.Tasks;

namespace SiemensHmi.TestStandDemo.Interfaces;

public interface ISerialConsole : IInstrument
{
    Task<string> QueryAsync(string command, CancellationToken cancellationToken = default);
}
