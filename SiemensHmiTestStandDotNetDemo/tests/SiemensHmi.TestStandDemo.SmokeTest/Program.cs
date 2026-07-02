using SiemensHmi.TestStandDemo;

var station = new HmiPanelTestStation();

Require(station.InitializeStation().Contains("initialized", StringComparison.OrdinalIgnoreCase), "Station did not initialize.");
Require(station.SetFixtureRelay(1, true), "Fixture relay did not close.");
Require(Between(station.ApplyPower(24.0, 1.2), 0.20, 0.75), "Power current outside expected range.");
Require(Between(station.MeasureVoltage("24V_IN"), 23.5, 24.5), "24V measurement outside expected range.");
Require(Between(station.MeasureCurrent("BACKLIGHT"), 0.12, 0.25), "Backlight current outside expected range.");
Require(station.QuerySerial("BOOT?").Contains("BOOT=OK", StringComparison.OrdinalIgnoreCase), "Boot query failed.");
Require(station.QuerySerial("VER?").Contains("WINCC-UNIFIED", StringComparison.OrdinalIgnoreCase), "Version query failed.");
Require(Between(station.PingDevice("192.168.10.70"), 0.0, 25.0), "Ping latency outside expected range.");
Require(Between(station.CheckTcpPort("192.168.10.70", 4840), 0.0, 50.0), "TCP port check outside expected range.");
Require(station.ReadFaultSummary().Contains("FAULTS=0", StringComparison.OrdinalIgnoreCase), "Fault summary failed.");
Require(station.SafeState().Contains("Safe state", StringComparison.OrdinalIgnoreCase), "SafeState failed.");

Console.WriteLine("SMOKE TEST PASS");

static bool Between(double value, double low, double high)
{
    return value >= low && value <= high;
}

static void Require(bool condition, string message)
{
    if (!condition)
    {
        throw new InvalidOperationException(message);
    }
}
