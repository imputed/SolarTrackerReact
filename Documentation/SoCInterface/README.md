# SolarTracker SoC Interface

.NET 10 background worker that runs natively on the SoC hardware (Raspberry Pi
class device) and talks to the Backend over SignalR. The worker is the only
process in the stack that touches GPIO. Unlike the Backend and the Frontend,
it is **not** containerized: reproducibility comes from a self-contained
`dotnet publish` plus a systemd unit.

## Runtime Model

- One worker process per installation site, one installation site per SoC.
- Outbound-only: no listening ports, no public address. The worker dials out
  to the Backend's `/hubs/soc-interface` over a WebSocket and authenticates
  with a bearer token obtained through the interactive pairing flow at
  `POST /api/v1/soc-pairings/start` plus polling `POST /api/v1/soc-pairings/token`.
- Closed-loop motor control runs **on-device**. The Backend hands the worker
  a target tilt; the worker reads the tilt, drives motors, waits, stops, and
  reports the final outcome.
- Hosted as a systemd unit (`solartracker-soc.service`). Configuration files
  live in `/etc/solartracker-soc.env` and never under version control.

## Project Layout

The worker is a single .NET project with folder-based DDD layering. Layer
dependencies are enforced by convention: `Domain` -> none, `Application` ->
`Domain`, `Infrastructure` -> `Domain` (implements ports), `Presentation` ->
all of the above.

```
Domain/
  Abstractions/        Hardware ports (ILinearMotorActuator, ITiltSensor,
                       ICurrentSensor, IStepClock). Pure interfaces; no I/O.
  Sensing/             TiltMeasurement, CurrentMeasurement, GpioPin value objects.
  Steering/            SteeringDirection, LinearMotor, LinearMotorPinPair,
                       ClosedLoopMoveBudget, StepDuration, ClosedLoopMoveResult,
                       ClosedLoopMoveOutcome, ClosedLoopMoveCoordinator
                       (stateless domain service implementing the iteration).
  Errors/              DomainTextCatalog.

Application/
  Authentication/      DeviceTokenHolder (in-memory current-token cache used by
                       the hub connection), IDeviceTokenStore (port).
  Pairing/             ISoCPairingClient (port), PairingFlow (orchestrator
                       that calls /soc-pairings/start, surfaces the user code,
                       polls /soc-pairings/token, and persists the token).
  UseCases/            One file per hub use case:
                         ApplySteeringUseCase, StopSteeringUseCase,
                         ReadTiltUseCase, ReadPanelInstrumentationUseCase,
                         MovePanelToTargetUseCase.
  Mapping/             MovePanelToTargetMapping, SteeringContractMapping.
                       Pure mappings between wire-level realtime contracts
                       (linked from the Backend) and SoC domain types.
  Logging/             ApplicationLog with source-generated [LoggerMessage].

Infrastructure/
  Authentication/      FileDeviceTokenStore (atomic write, chmod 0600 on Unix).
  Pairing/             HttpSoCPairingClient (typed HttpClient bound to
                       SoCInterface:BackendUrl).
  Hardware/            Real GPIO adapters (GpioLinearMotorActuator,
                       GpioTiltSensor, GpioCurrentSensor, SystemStepClock) and
                       deterministic fakes (FakeLinearMotorActuator,
                       FakeTiltSensor, FakeCurrentSensor) selected by config.
  Logging/             InfrastructureLog with source-generated [LoggerMessage].
  Errors/              InfrastructureTextCatalog.

Presentation/
  SoCInterfaceWorker         BackgroundService entry point.
  Composition/               Service-collection extensions wiring DI.
  Configuration/             Options types: SoCInterfaceClientOptions,
                             SoCInterfaceMode, PanelSensorCapabilitiesOptions.
  Realtime/                  SoCHubConnectionFactory builds the HubConnection;
                             SoCHubMethodBindings subscribes all hub-client
                             handlers via SoCInterfaceHubMethods.Client.*
                             constants linked from the Backend.
```

## Domain Behaviour

- A `TiltMeasuringUnit` reads from one GPIO pin and returns a
  `TiltMeasurement` clamped to `0..90` deg.
- A `CurrentMeasuringUnit` reads from one GPIO pin and returns a
  `CurrentMeasurement` in milliamperes.
- A `LinearMotor` is driven by exactly two GPIO pins (move-up and move-down).
  Only one of the pair may be high at any moment; a `Stop` drives both low.
- `ClosedLoopMoveCoordinator` is a stateless domain service. It receives the
  sensor, the actuator, the clock, the budget (`ClosedLoopMoveBudget`), and
  the per-step duration (`StepDuration`) as method parameters, then iterates
  read tilt -> compare to target -> drive motors for one step -> wait ->
  stop -> re-read tilt until within threshold, the iteration budget is
  exhausted, the movement reverts, or recovery fails.
- `ClosedLoopMoveResult` always carries the last observed `TiltMeasurement`
  so the Application layer can return the final tilt to the Backend.

## Wire-Contract Sharing

The realtime wire contracts (`SoCInterfaceHubMethods`, all `Realtime/Contracts/*`
records and enums) are owned by the Backend and live under
`SolarTracker.Backend/SolarTracker.Application/Realtime/`. The SoC project
references them through MSBuild `<Compile Include="..." LinkBase="..." />`
items in `SolarTracker.SoCInterface.csproj`; no types are duplicated.

Hub-method names are referenced exclusively through
`SoCInterfaceHubMethods.Client.*` and (currently empty)
`SoCInterfaceHubMethods.Server.*` constants on both sides.

## Hub Method Bindings

`SoCHubMethodBindings` registers one handler per client-invoked hub method.
Handlers are thin: unwrap the wire payload, call the matching use case, wrap
the result back into the wire shape.

| Hub method (Client.*)     | Use case                          | Hardware path                                                       |
| ------------------------- | --------------------------------- | ------------------------------------------------------------------- |
| `MoveUp`                  | `ApplySteeringUseCase` (up)       | `ILinearMotorActuator` drives the up pin high, releases the down pin. |
| `MoveDown`                | `ApplySteeringUseCase` (down)     | `ILinearMotorActuator` drives the down pin high, releases the up pin. |
| `Stop`                    | `StopSteeringUseCase`             | `ILinearMotorActuator` releases both pins.                          |
| `ReadTilt`                | `ReadTiltUseCase`                 | `ITiltSensor` reads one measurement and returns it as `TiltReadResponse`. |
| `ReadPanelInstrumentation`| `ReadPanelInstrumentationUseCase` | Reads tilt and current in one round-trip; returns `PanelInstrumentationSampleStatus` (`Complete` / `PartialTiltOnly` / `PartialCurrentOnly` / `Unsupported`) based on `PanelSensorCapabilitiesOptions`. |
| `MovePanelToTarget`       | `MovePanelToTargetUseCase`        | Composes one `ClosedLoopMoveCoordinator` iteration; returns `PanelMoveOutcome` plus the final tilt. |

## Capabilities

`PanelSensorCapabilitiesOptions` enables or disables sensors independently:

| Option                                      | Effect                                                                                          |
| ------------------------------------------- | ----------------------------------------------------------------------------------------------- |
| `SoCInterface__Capabilities__TiltEnabled`   | When `false`, `ReadPanelInstrumentation` returns `PartialCurrentOnly` (or `Unsupported` if both are off). |
| `SoCInterface__Capabilities__CurrentEnabled`| When `false`, `ReadPanelInstrumentation` returns `PartialTiltOnly` (or `Unsupported` if both are off).    |

Both default to `true`. The Backend persists a sample only when the response
status is `Complete`; partial and unsupported reads are logged and dropped.

## HubConnection Lifecycle

`SoCHubConnectionFactory` builds the `HubConnection` with:

- WebSocket transport.
- Automatic reconnect enabled with a documented backoff (`0s, 2s, 5s, 10s,
  30s, capped at 30s`).
- `AccessTokenProvider` callback that supplies the device token. The token
  value is **never** logged.
- Source-generated log messages for `Reconnecting`, `Reconnected`, and
  `Closed`. Exceptions are not swallowed.

The `Stop` command on shutdown drives all motor pins low; the domain enforces
that invariant even when the caller forgets.

## Fake / Real Mode Switch

Selection between real GPIO and in-process fakes is driven exclusively by
`SoCInterface:Mode = Real | Fake`. The worker never branches on
`OperatingSystem.IsLinux()` or `RuntimeInformation` to pick an adapter.

- `Real`: `GpioLinearMotorActuator`, `GpioTiltSensor`, `GpioCurrentSensor`,
  `SystemStepClock`. Requires `System.Device.Gpio` access and membership in
  the `gpio` group on the device.
- `Fake` (default): `FakeLinearMotorActuator`, `FakeTiltSensor`,
  `FakeCurrentSensor`. Deterministic, suitable for unit tests and a
  workstation without GPIO.

`IStepClock` does not have a fake counterpart; unit tests substitute the port
directly.

## Configuration

| Variable                                       | Required | Purpose                                                                                                                 |
| ---------------------------------------------- | -------- | ----------------------------------------------------------------------------------------------------------------------- |
| `SoCInterface__BackendUrl`                     | yes      | Base URL of the **SoC edge** (the `soc-edge` reverse proxy in front of the Backend; format `http(s)://host:port`, no path). Never set this to the Backend host port directly, and never to the Frontend BFF (`http://…:3000/api/v1/…`). See *Network exposure* below. |
| `SoCInterface__DeviceTokenStorePath`           | yes      | Absolute path where the paired bearer token is persisted. Production default: `/var/lib/solartracker-soc/device-token`. |
| `SoCInterface__DeviceToken`                    | no       | Optional override. When set, short-circuits the pairing flow and is used as-is. Useful for tests and migrations.       |
| `SoCInterface__Mode`                           | no       | `Real` (GPIO) or `Fake` (default, in-process simulator).                                                                |
| `SoCInterface__Capabilities__TiltEnabled`      | no       | Disable tilt readings (`true` default).                                                                                 |
| `SoCInterface__Capabilities__CurrentEnabled`   | no       | Disable current readings (`true` default).                                                                              |

The token must never live in the repository or in shell history. After
pairing, the worker writes the plaintext token to `DeviceTokenStorePath` with
`chmod 0600` on Unix. Local development can rely on the pairing flow (a fresh
checkout boots straight into pairing) or, for headless test setups, on
`dotnet user-secrets` keyed by the project's `UserSecretsId`.

## Network Exposure

The SoC worker is **external** to the Compose stack: it runs natively on the
device and reaches the Backend over the network. To keep the operational
Backend surface closed against external devices, the Compose stack ships a
dedicated reverse-proxy service `soc-edge` (nginx, see
`infra/soc-edge/nginx.conf`). Two distinct host ports / hostnames make this
boundary explicit:

| Host port (default) | Purpose                                | Reachable surface                                                                              |
| ------------------- | -------------------------------------- | ---------------------------------------------------------------------------------------------- |
| `BACKEND_PORT` (8080) | Operator/dev: full `/api/v1/...`, Scalar, `/health`. **Not** exposed publicly in production. | Full Backend API.                                                                              |
| `SOC_EDGE_PORT` (8081) | External SoC devices. The only surface the SoC worker is ever pointed at. | `POST /api/v1/soc-pairings/start`, `POST /api/v1/soc-pairings/token`, `/hubs/soc-interface/*`. |

The edge proxy returns `404` for every path outside the allowlist. The
SignalR location preserves `Upgrade`/`Connection` headers so WebSocket
negotiation works end-to-end. Pairing locations are method-restricted
(`POST` only); the hub location accepts the full set of methods SignalR
needs (GET/POST/DELETE/OPTIONS plus WebSocket upgrade).

The SoC worker must therefore set `SoCInterface__BackendUrl` to the **edge**
URL, never to the Backend host port directly and never to the Frontend BFF
(`http://…:3000/api/v1/...`, which is the browser-only trust boundary per
`/.cursor/rules/02-api-contract.mdc`).

Production deployment recommendations:

- Terminate TLS at the `soc-edge` (or an upstream load balancer in front of
  it). The Backend itself stays HTTP behind the proxy on the private network.
- Restrict the source IPs allowed to reach `SOC_EDGE_PORT` to the device
  VLAN / VPN if your topology supports it.
- Do not publish `BACKEND_PORT` to the public internet; keep it on the
  operator network only.

## Boot Flow

On every startup `SoCInterfaceWorker` resolves the token in this order:

1. **Configuration override** (`SoCInterface__DeviceToken` set to a non-empty
   value). Used as-is. `ApplicationLog.DeviceTokenLoadedFromConfiguration`.
2. **Persisted store** (`DeviceTokenStorePath` exists and contains a non-empty
   line). `ApplicationLog.DeviceTokenLoadedFromStore`.
3. **Interactive pairing** (no token from either source above). The worker
   logs `ApplicationLog.PairingFlowEntering` and starts the pairing flow.

Pairing flow:

1. `POST /api/v1/soc-pairings/start` returns `userCode`, `formattedUserCode`,
   `deviceCode`, `intervalSeconds`, `expiresInSeconds`, and the relative
   `verificationUri`.
2. The worker emits a single `Warning` log line containing the
   `formattedUserCode` and the `verificationUri`. The operator opens the
   SolarTracker frontend (`/pairings`), sees the pending pairing in the list,
   chooses the target installation site and the device name, and approves.
3. The worker polls `POST /api/v1/soc-pairings/token` every `intervalSeconds`
   with the `deviceCode`. On `Approved`, it persists the returned token via
   `FileDeviceTokenStore.SaveAsync` (atomic write + `chmod 0600`), seeds
   `DeviceTokenHolder`, and proceeds to open the hub connection.
4. On `Denied` or `Expired`, the worker restarts the flow (new `userCode`).
   Transport failures back off for 10 seconds before retrying.

The hub's `AccessTokenProvider` reads from `DeviceTokenHolder`, so a freshly
paired token takes effect on the next reconnect without restarting the host.

## Provisioning a Device

1. **Publish self-contained** from a build machine:

   ```bash
   dotnet publish SolarTracker.SoCInterface/SolarTracker.SoCInterface/SolarTracker.SoCInterface.csproj \
     -c Release \
     -r linux-arm64 \
     --self-contained true \
     -o ./publish
   ```

   For 32-bit Raspberry Pi systems use `-r linux-arm`.

2. **Deploy + systemd**:

   ```bash
   sudo install -m 0755 -d /opt/solartracker-soc
   sudo rsync -a ./publish/ /opt/solartracker-soc/
   sudo useradd -r -s /usr/sbin/nologin solartracker || true
   sudo usermod -aG gpio solartracker
   sudo install -m 0755 -d /var/lib/solartracker-soc
   sudo chown solartracker:solartracker /var/lib/solartracker-soc
   sudo chmod 0700 /var/lib/solartracker-soc
   sudo install -m 0644 SolarTracker.SoCInterface/deployment/solartracker-soc.service \
     /etc/systemd/system/solartracker-soc.service
   sudo install -m 0600 /dev/stdin /etc/solartracker-soc.env <<'EOF'
   SoCInterface__BackendUrl=https://solartracker-soc-edge.local:8081
   SoCInterface__DeviceTokenStorePath=/var/lib/solartracker-soc/device-token
   SoCInterface__Mode=Real
   SoCInterface__Capabilities__TiltEnabled=true
   SoCInterface__Capabilities__CurrentEnabled=true
   EOF
   sudo systemctl daemon-reload
   sudo systemctl enable --now solartracker-soc.service
   ```

3. **Pair the device** by tailing the journal:

   ```bash
   journalctl -u solartracker-soc.service -f
   ```

   When the worker prints the pairing warning with the `formattedUserCode`,
   open the SolarTracker frontend, navigate to `/pairings`, pick the pending
   entry, assign the installation site, and approve. The worker logs
   `Pairing approved; device token persisted.` and connects to the hub.

4. **Switch the Backend into SignalR mode**: set `SOC_INTERFACE_MODE=SignalR`
   in `.env` and run `docker compose up -d backend`. Only then are steering
   commands actually dispatched to the SoC.

## Operations

```bash
systemctl status solartracker-soc.service
journalctl -u solartracker-soc.service -f
```

If a token gets compromised:

```bash
curl -X DELETE http://<backend-host>:8080/api/v1/soc-devices/<id>
sudo rm /var/lib/solartracker-soc/device-token
sudo systemctl restart solartracker-soc.service
```

The worker then re-enters the pairing flow.

## Tests

```bash
dotnet test SolarTracker.SoCInterface/SolarTracker.SoCInterface.slnx
```

All SoC tests are pure unit tests (xUnit + Moq). GPIO, `HubConnection`, and
the file system are exercised exclusively through test doubles.

## Logging

- `Application/Logging/ApplicationLog` and
  `Infrastructure/Logging/InfrastructureLog` carry every log message as a
  source-generated `[LoggerMessage]`.
- Routine sensor reads stay at `Debug`. Reconnect events, capability
  fallbacks, and movement failures log at `Warning` or `Error`.
- Device tokens are never logged in any form.
