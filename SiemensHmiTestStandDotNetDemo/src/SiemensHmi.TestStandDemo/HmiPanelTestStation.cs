namespace SiemensHmi.TestStandDemo;

using System;
using SiemensHmi.TestStandDemo.Interfaces;

public sealed class HmiPanelTestStation
{
    private readonly IRelayController _relayBoard;
    private readonly IMultimeter _daq;
    private readonly IPowerSupply _powerSupply;
    private readonly ISerialConsole _serialConsole;
    private readonly INetworkInterface _network;
    private bool _initialized;

    // Parameterless ctor kept for compatibility with callers (NI TestStand .NET adapter)
    public HmiPanelTestStation()
        : this(new Simulation.RelayController(),
               new Simulation.Multimeter(),
               new Simulation.PowerSupply(),
               new Simulation.SerialConsole(),
               new Simulation.NetworkInterface())
    {
    }

    // DI-friendly ctor for tests and hosts that can provide real instrument implementations
    internal HmiPanelTestStation(IRelayController relayBoard, IMultimeter daq, IPowerSupply powerSupply, ISerialConsole serialConsole, INetworkInterface network)
    {
        _relayBoard = relayBoard ?? throw new ArgumentNullException(nameof(relayBoard));
        _daq = daq ?? throw new ArgumentNullException(nameof(daq));
        _powerSupply = powerSupply ?? throw new ArgumentNullException(nameof(powerSupply));
        _serialConsole = serialConsole ?? throw new ArgumentNullException(nameof(serialConsole));
        _network = network ?? throw new ArgumentNullException(nameof(network));
    }

    public string InitializeStation()
    {
        _initialized = true;
        return "Station initialized: relay board, DAQ, power supply, serial console, and network interface ready.";
    }

    public bool SetFixtureRelay(int channel, bool closed)
    {
        RequireInitialized();
        _relayBoard.SetAsync(channel, closed).GetAwaiter().GetResult();
        return _relayBoard.ReadAsync(channel).GetAwaiter().GetResult();
    }

    public double ApplyPower(double volts, double currentLimitAmps)
    {
        RequireInitialized();
        return _powerSupply.ApplyAsync(volts, currentLimitAmps).GetAwaiter().GetResult();
    }

    public double MeasureVoltage(string signalName)
    {
        RequireInitialized();
        return _daq.MeasureVoltageAsync(signalName).GetAwaiter().GetResult();
    }

    public double MeasureCurrent(string signalName)
    {
        RequireInitialized();
        return _daq.MeasureCurrentAsync(signalName).GetAwaiter().GetResult();
    }

    public string QuerySerial(string command)
    {
        RequireInitialized();
        return _serialConsole.QueryAsync(command).GetAwaiter().GetResult();
    }

    public double PingDevice(string ipAddress)
    {
        RequireInitialized();
        return _network.PingAsync(ipAddress).GetAwaiter().GetResult();
    }

    public double CheckTcpPort(string ipAddress, int port)
    {
        RequireInitialized();
        return _network.CheckTcpPortAsync(ipAddress, port).GetAwaiter().GetResult();
    }

    public string ReadFaultSummary()
    {
        RequireInitialized();
        return _serialConsole.QueryAsync("FAULTS?").GetAwaiter().GetResult();
    }

    public string SafeState()
    {
        _relayBoard.OpenAllAsync().GetAwaiter().GetResult();
        _powerSupply.DisableAsync().GetAwaiter().GetResult();
        _initialized = false;
        return "Safe state complete: fixture relays open and DUT power disabled.";
    }

    private void RequireInitialized()
    {
        if (!_initialized)
        {
            throw new InvalidOperationException("InitializeStation must be called before running test steps.");
        }
    }
}
