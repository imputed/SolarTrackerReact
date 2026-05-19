# Backend domain model

Persistent entities and inventory rules for `SolarTracker.Backend`. HTTP routes
are in [api.md](api.md); SoC realtime in [realtime.md](realtime.md).

## Entities

- `InstallationSite` (root location): name plus WGS84 coordinates, owns a
  collection of `SolarPanel`.
- `SolarPanel`: belongs to one `InstallationSite`, stores the paired SoC
  `SolarModuleGuid` plus the `HardwareConfigurationGuid`, and optionally carries
  - a `TiltMeasuringUnit` semantic inventory row,
  - a `CurrentMeasuringUnit` semantic inventory row,
  - a collection of ordered `LinearMotor` semantic inventory rows.
- `SolarTrackingConfiguration` (per panel): position threshold in degrees,
  step duration, max adjustment steps, and the `Enabled` flag that toggles
  whether the optimisation loop touches this panel. Default threshold is `1`
  deg; `Enabled` defaults to `true`.
- `SolarOptimizationScheduleConfiguration` (singleton): polling interval in
  minutes for the optimization loop.
- `PanelInstrumentationSample`: append-only row capturing one paired tilt +
  current reading. Indexed on `(SolarPanelId, RecordedAtUtc)` for time-range
  queries per panel.
- `PanelInstrumentationCaptureScheduleConfiguration` (singleton): polling
  interval for the instrumentation capture loop.
- `SoCDevice`: one per installation site, persistent identity for the SoC
  worker; only the bearer-token hash is stored.

## Hardware inventory

The Backend stores hardware as panel-owned semantic inventory only. Component
rows may have internal database keys, but public panel DTOs expose only sensor
or motor type/name plus motor order. GPIO pins, I2C addresses, and multiplexer
channels are SoC-local runtime configuration and are not persisted by the
Backend.

Hardware rows are created by SoC pairing and surfaced only through nested
`SolarPanelDto` inventory. The former public component endpoints for linear
motors, tilt measuring units, and current measuring units are removed.
