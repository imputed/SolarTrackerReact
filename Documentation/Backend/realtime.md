# Backend realtime and hardware ports

SignalR hub contract and how the Application layer reaches SoC hardware.
HTTP routes: [api.md](api.md). Operations (logging, security): [operations.md](operations.md).

## Realtime hub

- Path: `/hubs/soc-interface`, transport: WebSocket.
- Authentication: `[Authorize]` with the `SoCDevice` scheme.
  `SoCDeviceAuthenticationHandler` checks the bearer token against the stored
  hash and adds the device id and installation site id as claims.
  `SoCInterfaceHub` reads those claims via `SoCDevicePrincipalExtensions`;
  identifiers from method parameters are not trusted.
- `ISoCConnectionRegistry` is the authoritative map (`deviceId` -> connection,
  `installationSiteId` -> `deviceId`). The hub registers on `OnConnectedAsync`,
  unregisters on `OnDisconnectedAsync`. Displacements (same device reconnects,
  installation site reassigned to a new device) are logged as warnings via
  `ApiLog.SoCDeviceConnectionDisplaced` / `SoCDeviceInstallationSiteReassigned`.
- `SoCInterfaceHubMethods.Client.*` is the only place where hub-method names
  live; both sides reference the constants.

The SoC does not invoke any server-side hub method today.

### Methods invoked on the SoC

| Method | Direction | Payload | Used by |
| ------ | --------- | ------- | ------- |
| `MoveUp` | Fire-and-forget (`SendAsync`) | `SolarPanelHardwareRequest` with backend panel id and module GUID | Manual UI steering. |
| `MoveDown` | Fire-and-forget | `SolarPanelHardwareRequest` | Manual UI steering. |
| `Stop` | Fire-and-forget | `SolarPanelHardwareRequest` | Manual UI steering and automatic safety stop. |
| `ReadTilt` | Request/response (`InvokeAsync`) | `SolarPanelHardwareRequest` -> `TiltReadResponse` | Read-only tilt aggregation. |
| `ReadPanelInstrumentation` | Request/response | `ReadPanelInstrumentationRequest` -> `ReadPanelInstrumentationResponse` (`PanelInstrumentationSampleStatus`) | Background instrumentation capture and manual live measurement from the Frontend. |
| `MovePanelToTarget` | Request/response | `MovePanelToTargetRequest` -> `MovePanelToTargetResponse` (`PanelMoveOutcome`) | Closed-loop autonomous optimization. Returns the final tilt or a failure diagnostic. |
| `PairingRevoked` | Fire-and-forget (`SendAsync`) | none | Sent when an operator revokes configured pairing for the installation site. The SoC worker stops the hub connection. |

## Hardware ports

The Application layer talks to hardware exclusively through
`SolarTracker.Domain.Abstractions`:

- `IPanelMovementExecutor.MoveToTargetAsync(SolarPanel, targetDegrees, ...)`
- `ISteeringCommandReceiver.MoveUpAsync / MoveDownAsync / StopAsync(installationSiteId, solarPanelId, solarModuleGuid, linearMotorId, ...)`
- `ITiltMeasuringUnitPositionReader.GetCurrentPositionAsync(installationSiteId, TiltMeasuringUnit, ...)`
- `IPanelInstrumentationReader.ReadAsync(SolarPanel, ...)`

Hardware ports are registered from `SoCInterface:Mode` in two places:

- `Fake` (default, development and CI): `AddSolarInfrastructure` registers
  in-process adapters from `SolarTracker.Infrastructure/Hardware/`.
- `SignalR`: `AddSoCInterfacePorts` in the Api registers adapters in
  `SolarTracker.Api/Realtime/Adapters/` that dispatch through
  `IHubContext<SoCInterfaceHub>`. They resolve the target connection through
  `ISoCConnectionRegistry.GetConnectionIdByInstallationSite`, apply a linked
  per-invoke timeout (`SoCInterface:HubInvokeTimeoutSeconds`, default `45`), and
  throw `SoCDeviceNotConnectedException` when no SoC is online or
  `SoCHubInvokeTimeoutException` when the SoC does not respond in time (HTTP
  callers receive `504 Gateway Timeout`).

Wire-contract violations from the SoC surface as `InvalidDataException` with
text taken from `SolarTracker.Api/Realtime/Adapters/SoCAdapterTextCatalog`.
