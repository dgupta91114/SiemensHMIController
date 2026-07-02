# Siemens HMI TestStand .NET Demo

Interview demo for a manufacturing test software role using NI TestStand as the
test executive and C#/.NET as the device-communication layer. The project models
a production functional test station for a Siemens-style HMI panel with simulated
relay control, power application, DAQ measurements, serial communication, and
network checks.

## What This Demonstrates

- NI TestStand sequence orchestration with setup, main test, limits, reporting,
  and cleanup flow.
- C# class library consumed through the TestStand .NET Adapter.
- Object-oriented instrument boundaries for relay, multimeter/DAQ, power supply,
  serial console, and network interface simulation.
- Manufacturing-test patterns: fixture interlock, 24 V input power, HMI identity
  query, firmware/runtime check, Ethernet/OPC UA readiness, fault summary, and
  safe-state teardown.

## Repository Layout

```text
.
|-- HMI_Sequence.seq                         # NI TestStand sequence
|-- HMI_Sequence_Report[...].xml             # TestStand ATML report from a passing run
|-- HMI_Sequence_Report[...].xml.html        # Rendered TestStand report
|-- SiemensHmi.TestStandDemo.dll             # Built DLL copy used by the sequence/demo
|-- SiemensHmi.TestStandDemo.deps.json       # .NET runtime dependency file
|-- SiemensHmi.TestStandDemo.pdb             # Debug symbols
`-- SiemensHmiTestStandDotNetDemo
    |-- SiemensHmiTestStandDotNetDemo.sln
    |-- src/SiemensHmi.TestStandDemo         # C# class library
    `-- tests/SiemensHmi.TestStandDemo.SmokeTest
```

## C# Library

Main class exposed to TestStand:

```text
SiemensHmi.TestStandDemo.HmiPanelTestStation
```

Important TestStand-facing methods:

| Method | Purpose |
| --- | --- |
| `InitializeStation()` | Creates the ready state for the simulated station. |
| `SetFixtureRelay(int channel, bool closed)` | Simulates fixture relay control and readback. |
| `ApplyPower(double volts, double currentLimitAmps)` | Applies DUT input power and returns current draw. |
| `MeasureVoltage(string signalName)` | Returns simulated DAQ voltage for signals such as `24V_IN`. |
| `MeasureCurrent(string signalName)` | Returns simulated current for signals such as `BACKLIGHT`. |
| `QuerySerial(string command)` | Simulates serial boot, firmware, and calibration queries. |
| `PingDevice(string ipAddress)` | Simulates Ethernet reachability latency. |
| `CheckTcpPort(string ipAddress, int port)` | Simulates service readiness, including OPC UA port `4840`. |
| `ReadFaultSummary()` | Returns the simulated HMI fault summary. |
| `SafeState()` | Opens fixture relays and disables DUT power. |

The public API intentionally uses primitive values (`string`, `bool`, `int`,
`double`) so TestStand can call methods cleanly through the .NET Adapter.

## TestStand Sequence

Open this file in NI TestStand:

```text
HMI_Sequence.seq
```

The sequence uses the .NET Adapter to call the C# DLL. The typical flow is:

| Group | Step | Expected Result |
| --- | --- | --- |
| Setup | Station setup and initialization | Action steps complete without error. |
| Main | Fixture relay readback | Pass/Fail is true. |
| Main | Apply 24 V power | Current is within `0.20 A` to `0.75 A`. |
| Main | Measure 24 V input | Voltage is within `23.5 V` to `24.5 V`. |
| Main | Measure backlight current | Current is within `0.12 A` to `0.25 A`. |
| Main | Serial boot banner | Response contains `BOOT=OK`. |
| Main | Firmware/runtime identity | Response contains `WINCC-UNIFIED`. |
| Main | Ethernet ping | Latency is within `0 ms` to `25 ms`. |
| Main | OPC UA service port | Latency is within `0 ms` to `50 ms` for TCP `4840`. |
| Main | Fault summary | Response contains `FAULTS=0`. |
| Cleanup | Safe state | Relays open and DUT power disabled. |

## Build And Verify

Build the C# solution:

```powershell
cd C:\Users\debod\source\repos\Siemens_Teststand_Demo\SiemensHmiTestStandDotNetDemo
dotnet build .\SiemensHmiTestStandDotNetDemo.sln
```

Run the smoke test:

```powershell
dotnet .\tests\SiemensHmi.TestStandDemo.SmokeTest\bin\Debug\net8.0\SiemensHmi.TestStandDemo.SmokeTest.dll
```

Expected output:

```text
SMOKE TEST PASS
```

## Current Verification Status

- C# solution builds successfully.
- Smoke test passes.
- Included TestStand report shows `HMI_Sequence.seq#MainSequence` completed with
  outcome `Passed`.

## Interview Talking Points

- TestStand owns execution flow, limits, operator-facing results, and cleanup.
- C# owns device communication boundaries and can swap simulated instruments for
  real relay-board, DAQ, serial, power-supply, and network drivers.
- The design mirrors production/NPI test work: simple station facade for
  TestStand, small instrument interfaces underneath, deterministic measurements,
  and safe-state behavior after failures or aborts.
