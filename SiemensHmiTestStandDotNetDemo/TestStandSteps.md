# TestStand Step Cheat Sheet

Use the TestStand .NET Adapter with:

```text
Assembly:
C:\Users\debod\source\repos\SiemensHmiTestStandDotNetDemo\src\SiemensHmi.TestStandDemo\bin\Debug\net8.0\SiemensHmi.TestStandDemo.dll

Class:
SiemensHmi.TestStandDemo.HmiPanelTestStation
```

Recommended flow:

| Group | Step name | Method | Type |
| --- | --- | --- | --- |
| Setup | Initialize station | `InitializeStation()` | Action |
| Main | Fixture interlock relay | `SetFixtureRelay(1, true)` | Pass/Fail |
| Main | Apply 24V input power | `ApplyPower(24.0, 1.2)` | Numeric Limit, 0.20 to 0.75 A |
| Main | Measure 24V input | `MeasureVoltage("24V_IN")` | Numeric Limit, 23.5 to 24.5 V |
| Main | Measure backlight current | `MeasureCurrent("BACKLIGHT")` | Numeric Limit, 0.12 to 0.25 A |
| Main | Serial boot banner | `QuerySerial("BOOT?")` | String Value contains `BOOT=OK` |
| Main | Firmware/runtime identity | `QuerySerial("VER?")` | String Value contains `WINCC-UNIFIED` |
| Main | Ethernet ping | `PingDevice("192.168.10.70")` | Numeric Limit, 0 to 25 ms |
| Main | OPC UA service port | `CheckTcpPort("192.168.10.70", 4840)` | Numeric Limit, 0 to 50 ms |
| Main | Fault summary | `ReadFaultSummary()` | String Value contains `FAULTS=0` |
| Cleanup | Safe state | `SafeState()` | Action, always run |

Interview framing:

- TestStand owns orchestration, limits, reports, and cleanup behavior.
- C# owns hardware communication boundaries and instrument simulation.
- The simulated modules map directly to production-test skills: relay control,
  DAQ measurements, serial communication, power control, network checks, and
  safe-state teardown.
