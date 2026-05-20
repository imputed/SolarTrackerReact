# SolarTracker SoC Interface

.NET 10 background worker that runs natively on the SoC hardware (Raspberry Pi
class device) and talks to the Backend over SignalR. The worker is the only
process in the stack that touches GPIO. Unlike the Backend and the Frontend,
it is **not** containerized: reproducibility comes from a self-contained
`dotnet publish` plus a systemd unit.

## Runtime Model

- One worker process per installation site, one installation site per SoC.
- One configured pin set per solar module attached to that SoC. Each pin set
  has a stable `SolarModuleGuid`; the whole config has a stable
  `HardwareConfigurationGuid`.
- Outbound-only: no listening ports, no public address. The worker dials out
  to the Backend's `/hubs/soc-interface` over a WebSocket and authenticates
  with a bearer token obtained through the interactive pairing flow at
  `POST /api/v1/soc-pairings/start` plus polling `POST /api/v1/soc-pairings/token`.
- Closed-loop motor control runs **on-device**. The Backend hands the worker
  a target tilt plus the paired module GUID; the worker reads the tilt, drives
  motors, waits, stops, and reports the final outcome.
- Hosted as a systemd unit (`solartracker-soc.service`). Configuration files
  live in `/etc/solartracker-soc.env` and never under version control.

## Project Layout

The worker is a single .NET project with folder-based DDD layering. Layer
dependencies are enforced by convention: `Domain` -> none, `Application` ->
`Domain`, `Infrastructure` -> `Domain` (implements ports), `Presentation` ->
all of the above.

### Enum placement

`SolarTracker.SoCInterface` defines all project-local enums under a single folder:

| Folder | Namespace |
| ------ | --------- |
| `SolarTracker.SoCInterface/Enums/` | `SolarTracker.SoCInterface.Enums` |

- One enum per file; do not add enums under `Domain/`, `Application/`, or `Presentation/`.
- Backend↔SoC wire enums remain in `SolarTracker.Contracts/SolarTracker.SoCContracts/`
  (`Realtime/Contracts/Enums/`, `Pairing/`).

#### `SoCInterfaceMode` (SoC vs Backend)

The SoC worker’s `SoCInterfaceMode` (`Fake`, `Real`) selects GPIO fakes vs real hardware on
the device. The Backend’s homonymous `SoCInterfaceMode` (`Fake`, `SignalR`) selects in-process
fakes vs SignalR adapters in the API process. Same name, different assemblies and values —
intentional duplication; do not merge into contracts unless both sides share identical semantics.

```
Enums/                 SteeringDirection, ClosedLoopMoveOutcome, PairingAttemptOutcome,
                       SoCInterfaceMode, StartupMenuSelection (internal).

Domain/
  Abstractions/        Hardware ports (ILinearMotorActuator, ITiltSensor,
                       ICurrentSensor, IStepClock). Pure interfaces; no I/O.
  Sensing/             TiltMeasurement, CurrentMeasurement, GpioPin,
                       I2cSensorEndpoint value objects.
  Steering/            LinearMotor, LinearMotorPinPair, ClosedLoopMoveBudget,
                       StepDuration, ClosedLoopMoveResult, ClosedLoopMoveCoordinator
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
  Hardware/            Real GPIO/I2C adapters (GpioLinearMotorActuator,
                       I2C-backed sensor readers, SystemStepClock) and
                       deterministic fakes selected by config.
  Logging/             InfrastructureLog with source-generated [LoggerMessage].
  Errors/              InfrastructureTextCatalog.

Presentation/
  SoCInterfaceWorker         BackgroundService entry point.
  Composition/               Service-collection extensions wiring DI.
  Configuration/             Options types: SoCInterfaceClientOptions,
                             PanelSensorCapabilitiesOptions, GpioPinSetOptions,
                             LinearMotorPinOptions (`Mode` uses `Enums/SoCInterfaceMode`).
  Realtime/                  SoCHubConnectionFactory builds the HubConnection;
                             SoCHubMethodBindings subscribes all hub-client
                             handlers via SoCInterfaceHubMethods.Client.*
                             constants linked from the Backend.
```

## Domain Behaviour

- A `TiltMeasuringUnit` reads an MPU-6050 over I2C through a TCA9548A channel and returns a
  `TiltMeasurement` clamped to `0..90` deg.
- A `CurrentMeasuringUnit` reads an INA219 over I2C through a TCA9548A channel and returns a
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

The Backend-to-SoC wire contracts (`SoCInterfaceHubMethods`, realtime request
and response records, pairing DTOs, and SoC hardware type DTOs) live in
`SolarTracker.Contracts/SolarTracker.SoCContracts/`. The Backend and
SoCInterface both reference that project; no types are duplicated and the
SoC project does not use MSBuild source links into Backend projects.

Hub-method names are referenced exclusively through
`SoCInterfaceHubMethods.Client.*` constants from the contracts project on both
sides.

## Hub Method Bindings

`SoCHubMethodBindings` registers one handler per client-invoked hub method.
Handlers are thin: unwrap the wire payload, call the matching use case, wrap
the result back into the wire shape. Steering commands (`MoveUp`, `MoveDown`,
`Stop`) log to stdout at `Information` when received and when completed
(`SteeringCommandReceived` / `SteeringCommandCompleted`, event ids `5100` /
`5104`); the actuator layer logs each drive/stop as well. The Backend must run
with `SoCInterface__Mode=SignalR` or hub traffic never reaches the worker.

| Hub method (Client.*)     | Use case                          | Hardware path                                                       |
| ------------------------- | --------------------------------- | ------------------------------------------------------------------- |
| `MoveUp`                  | `ApplySteeringUseCase` (up)       | Resolves the solar panel's local pin set and drives each configured motor up. |
| `MoveDown`                | `ApplySteeringUseCase` (down)     | Resolves the solar panel's local pin set and drives each configured motor down. |
| `Stop`                    | `StopSteeringUseCase`             | Resolves the solar panel's local pin set and releases all configured motor pins. |
| `ReadTilt`                | `ReadTiltUseCase`                 | Resolves the solar panel's MPU-6050 endpoint, selects the TCA9548A channel, reads one measurement, and returns it as `TiltReadResponse`. |
| `ReadPanelInstrumentation`| `ReadPanelInstrumentationUseCase` | Resolves the solar panel's MPU-6050 and INA219 endpoints, reads both in one round-trip, and returns `PanelInstrumentationSampleStatus` (`Complete` / `PartialTiltOnly` / `PartialCurrentOnly` / `Unsupported`) based on `PanelSensorCapabilitiesOptions`. |
| `MovePanelToTarget`       | `MovePanelToTargetUseCase`        | Resolves the solar panel's local pin set, runs closed-loop movement, and returns `PanelMoveOutcome` plus the final tilt. |
| `PairingRevoked`          | none (closes hub)                 | Backend pushes this when pairing is revoked in the UI; the worker calls `HubConnection.StopAsync()` so the device disconnects. |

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
- Automatic reconnect enabled with a bounded exponential backoff:
  `1s, 2s, 4s, 8s, 16s, 30s, 30s, 30s, 30s, 30s`.
- `AccessTokenProvider` callback that supplies the device token. The token
  value is **never** logged.
- Source-generated log messages for `Reconnecting`, `Reconnected`, and
  `Closed`. Exceptions are not swallowed.

Initial hub connection failures use the same 10-attempt backoff policy. When
the tenth initial attempt fails, or when SignalR automatic reconnect raises
`Closed` after exhausting all retry delays, the worker calls
`IHostApplicationLifetime.StopApplication()` and exits cleanly. The systemd
unit can then restart it via `Restart=on-failure`.

The `Stop` command on shutdown drives all motor pins low; the domain enforces
that invariant even when the caller forgets.

## Fake / Real Mode Switch

Selection between real GPIO and in-process fakes is driven exclusively by
`SoCInterface:Mode = Real | Fake`. The worker never branches on
`OperatingSystem.IsLinux()` or `RuntimeInformation` to pick an adapter.

- `Real`: `GpioLinearMotorActuator`, I2C-backed tilt/current sensors, and
  `SystemStepClock`. Requires GPIO/I2C device access and membership in the
  `gpio` group on the device.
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
| `SoCInterface__HardwareConfigurationGuid`      | yes      | Stable GUID for this complete SoC hardware configuration. Reusing it during pairing preserves existing Backend hardware row values. |
| `SoCInterface__Capabilities__TiltEnabled`      | no       | Disable tilt readings (`true` default).                                                                                 |
| `SoCInterface__Capabilities__CurrentEnabled`   | no       | Disable current readings (`true` default).                                                                              |
| `SoCInterface__I2c__BusId`                     | yes      | Raspberry Pi I2C bus id. Bus `1` uses SDA on physical pin 3 and SCL on physical pin 5.                                  |
| `SoCInterface__I2c__Multiplexer__Type`         | yes      | I2C multiplexer type. Current hardware uses `TCA9548A`.                                                                  |
| `SoCInterface__I2c__Multiplexer__Address`      | yes      | TCA9548A I2C address as decimal (`112` = `0x70`).                                                                        |
| `SoCInterface__PinSets__{n}__SolarModuleGuid`  | yes      | Stable GUID for the local solar module represented by pin set index `{n}`. The Backend links this to its integer `SolarPanel.Id` during pairing. |
| `SoCInterface__PinSets__{n}__TiltSensor__Type` | yes      | Tilt sensor type. Current hardware uses `MPU6050`.                                                                       |
| `SoCInterface__PinSets__{n}__TiltSensor__MultiplexerChannel` | yes | TCA9548A channel for the MPU-6050 (`0` for SD0/SC0).                                                       |
| `SoCInterface__PinSets__{n}__TiltSensor__DeviceAddress` | yes | MPU-6050 I2C address as decimal (`104` = `0x68`).                                                             |
| `SoCInterface__PinSets__{n}__CurrentSensor__Type` | yes   | Current sensor type. Current hardware uses `INA219`.                                                                     |
| `SoCInterface__PinSets__{n}__CurrentSensor__MultiplexerChannel` | yes | TCA9548A channel for the INA219 (`1` for SD1/SC1).                                                       |
| `SoCInterface__PinSets__{n}__CurrentSensor__DeviceAddress` | yes | INA219 I2C address as decimal (`64` = `0x40`).                                                                 |
| `SoCInterface__PinSets__{n}__LinearMotors__{m}__Type` | yes | Linear motor driver type. Current hardware uses `L298N`.                                                       |
| `SoCInterface__PinSets__{n}__LinearMotors__{m}__MoveUpPin`   | yes | Local GPIO pin that drives linear motor `{m}` upward.                                                        |
| `SoCInterface__PinSets__{n}__LinearMotors__{m}__MoveDownPin` | yes | Local GPIO pin that drives linear motor `{m}` downward.                                                      |
| `Logging__LogLevel__SolarTracker.SoCInterface` | no | Minimum log level for SoCInterface runtime diagnostics. `appsettings.Development.json` sets this to `Debug` for local console runs. |

The token must never live in the repository or in shell history. After
pairing, the worker writes the plaintext token to `DeviceTokenStorePath` with
`chmod 0600` on Unix. Local development can rely on the pairing flow (a fresh
checkout boots straight into pairing) or, for headless test setups, on
`dotnet user-secrets` keyed by the project's `UserSecretsId`.

Each pin set is complete: one MPU-6050 endpoint, one INA219 endpoint, and one
or more L298N motor pin pairs. `SolarModuleGuid` is the stable hardware
identity submitted during pairing. The Backend stores that GUID on the
`SolarPanel` row and keeps using the database integer `SolarPanel.Id` for the
Frontend. Realtime payloads carry both the Backend id and the module GUID so
existing command flows keep their integer id while the SoC resolves hardware
wiring locally from the GUID-backed pin set.

During interactive pairing, the worker reads `GET /api/v1/soc/hardware-types` from
the Backend and verifies that every configured hardware `Type` key exists in
that catalog. It then submits semantic inventory only to
`POST /api/v1/soc-pairings/start`: module GUID, sensor types, and motor type plus
ordinal. GPIO pins, multiplexer channels, and I2C addresses stay local to this
runtime configuration and are never sent to the Backend. Missing keys stop
pairing on the SoC side before a user code is shown, so operators see
configuration drift before the device is approved.

The reference wiring is:

| Component | Wiring |
| --------- | ------ |
| TCA9548A | `VIN` to Raspberry Pi physical pin 1 (`3.3V`), `GND` to physical pin 6, `SDA` to physical pin 3, `SCL` to physical pin 5. |
| MPU-6050 | `VCC` to physical pin 1, `GND` to physical pin 6, `SDA`/`SCL` to TCA9548A channel SD0/SC0. |
| INA219 | `VCC` to physical pin 1, `GND` to physical pin 6, `SDA`/`SCL` to TCA9548A channel SD1/SC1. |
| L298N | `IN1` to physical pin 11 (`GPIO 17`), `IN2` to physical pin 13 (`GPIO 27`), `GND` to physical pin 9 with common ground. |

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
| `SOC_EDGE_PORT` (8081) | External SoC devices. The only surface the SoC worker is ever pointed at. | `GET /api/v1/soc/hardware-types`, `POST /api/v1/soc-pairings/start`, `POST /api/v1/soc-pairings/token`, `/hubs/soc-interface/*`. |

The edge proxy returns `404` for every path outside the allowlist. The
SignalR location preserves `Upgrade`/`Connection` headers so WebSocket
negotiation works end-to-end. Pairing locations are method-restricted
(`POST` only), the hardware type catalog location is method-restricted
(`GET` only), and the hub location accepts the full set of methods SignalR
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

On every startup `SoCInterfaceWorker` shows a console menu:

1. **Pairing** starts the interactive pairing flow. After approval the worker
   persists the received token, seeds `DeviceTokenHolder`, and opens the
   SignalR hub connection.
2. **Manual Steering** lists the configured solar modules by `SolarModuleGuid`.
   The operator selects one module and can issue `Move Up`, `Move Down`, or `Stop`
   commands directly against the local actuator. The
   move period defaults to 1 second and can be changed from the menu on demand.
   Each move auto-stops all motors in the selected module after the selected
   period and prints feedback, for example `Module MoveUp executed for 1 second`.
   Exiting manual steering
   stops the worker.

Pairing flow:

1. `POST /api/v1/soc-pairings/start` returns `userCode`, `formattedUserCode`,
   `deviceCode`, `intervalSeconds`, `expiresInSeconds`, and the relative
   `verificationUri`.
2. The worker emits a single `Warning` log line containing the
   `formattedUserCode` and the `verificationUri`. The operator opens the
   SolarTracker frontend (`/pairings`), sees the pending pairing in the list,
   and approves. If the submitted hardware manifest matches one previous,
   disconnected pairing, the frontend offers reconnecting that existing device
   without asking for the site and name again; genuinely new or changed
   configurations still require choosing the target installation site and
   device name.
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
   SoCInterface__I2c__BusId=1
   SoCInterface__I2c__Multiplexer__Type=TCA9548A
   SoCInterface__I2c__Multiplexer__Address=112
   SoCInterface__PinSets__0__SolarPanelId=1
   SoCInterface__PinSets__0__TiltSensor__Type=MPU6050
   SoCInterface__PinSets__0__TiltSensor__MultiplexerChannel=0
   SoCInterface__PinSets__0__TiltSensor__DeviceAddress=104
   SoCInterface__PinSets__0__CurrentSensor__Type=INA219
   SoCInterface__PinSets__0__CurrentSensor__MultiplexerChannel=1
   SoCInterface__PinSets__0__CurrentSensor__DeviceAddress=64
   SoCInterface__PinSets__0__LinearMotors__0__Type=L298N
   SoCInterface__PinSets__0__LinearMotors__0__MoveUpPin=17
   SoCInterface__PinSets__0__LinearMotors__0__MoveDownPin=27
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
   entry, reconnect the matched existing device or assign the installation
   site, and approve. The worker logs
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
- The worker registers the console logging provider. Local runs with
  `DOTNET_ENVIRONMENT=Development` show `Information` and
  `Debug` diagnostics from `SolarTracker.SoCInterface` on stdout/stderr.
- Routine sensor reads stay at `Debug`. Reconnect events, capability
  fallbacks, and movement failures log at `Warning` or `Error`.
- Device tokens are never logged in any form.
