# Siemens HMI TestStand .NET Demo

Small C# class library for a TestStand interview demo. The project simulates a
production functional test station for a Siemens-style HMI panel.

## Build

```powershell
dotnet build .\SiemensHmiTestStandDotNetDemo.sln
```

DLL for TestStand:

```text
C:\Users\debod\source\repos\SiemensHmiTestStandDotNetDemo\src\SiemensHmi.TestStandDemo\bin\Debug\net8.0\SiemensHmi.TestStandDemo.dll
```

## TestStand .NET Adapter

Use the .NET Adapter and select:

```text
Assembly: C:\Users\debod\source\repos\SiemensHmiTestStandDotNetDemo\src\SiemensHmi.TestStandDemo\bin\Debug\net8.0\SiemensHmi.TestStandDemo.dll
Class:    SiemensHmi.TestStandDemo.HmiPanelTestStation
```

Create one object in setup and reuse it through locals, for example:

```text
Locals.Station = new SiemensHmi.TestStandDemo.HmiPanelTestStation()
```

Suggested sequence:

| Step | Method | TestStand step type | Expected |
| --- | --- | --- | --- |
| Setup | `InitializeStation()` | Action | No error |
| Fixture interlock | `SetFixtureRelay(1, true)` | Pass/Fail | True |
| Apply 24 V power | `ApplyPower(24.0, 1.2)` | Numeric Limit | 0.20 to 0.75 A |
| 24 V DAQ sense | `MeasureVoltage("24V_IN")` | Numeric Limit | 23.5 to 24.5 V |
| Backlight current | `MeasureCurrent("BACKLIGHT")` | Numeric Limit | 0.12 to 0.25 A |
| Serial boot check | `QuerySerial("BOOT?")` | String Value | Contains `BOOT=OK` |
| Firmware identity | `QuerySerial("VER?")` | String Value | Contains `WINCC-UNIFIED` |
| Ethernet ping | `PingDevice("192.168.10.70")` | Numeric Limit | 0 to 25 ms |
| OPC UA port | `CheckTcpPort("192.168.10.70", 4840)` | Numeric Limit | 0 to 50 ms |
| Fault summary | `ReadFaultSummary()` | String Value | Contains `FAULTS=0` |
| Cleanup | `SafeState()` | Action | Always run |

## Interview Fit

- C# OOP class library with small simulated instrument classes.
- TestStand-friendly public methods using primitive types.
- Manufacturing test pattern: setup, measurement, limits, identity checks, cleanup.
- Simulated relay board, DAQ, serial console, power supply, and network interface.
- HMI/networking context: firmware identity, WinCC Unified text, Ethernet, and OPC UA-style port readiness.
