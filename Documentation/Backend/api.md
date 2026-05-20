# Backend HTTP API

All routes are versioned under `/api/v1/`. Error responses use RFC 7807
`application/problem+json` produced by `AddProblemDetails()` plus the
`GlobalExceptionHandler`. Analyze endpoints accept an explicit predicate tree
(`All` / `Any` / leaf with operator + typed operand), with `skip`, `take`
(`<= 100`), and an optional `sortBy`.

Domain overview: [domain.md](domain.md). SignalR hub and hardware adapters:
[realtime.md](realtime.md).

## Hardware type catalog (`/api/v1/hardware-types`)

| Method | Path | Purpose |
| ------ | ---- | ------- |
| `GET` | `/` | List the Frontend-facing hardware type catalog with id, display name, category, and description. |
| `GET` | `/api/v1/soc/hardware-types` | List the SoC-facing hardware type catalog with stable key, display name, category, and description. |

Initial catalog rows cover `MPU6050`, `INA219`, `TCA9548A`, and `L298N`. The
SoCInterface local configuration keeps using these stable type keys while the
Backend owns the central metadata presented to clients. Infrastructure row ids
are exposed only to the Frontend-facing catalog; the SoC-facing contract uses
the stable `Key` instead.

## Installation sites (`/api/v1/installation-sites`)

| Method | Path | Purpose |
| ------ | ---- | ------- |
| `POST` | `/analyze` | Filtered list with paging and sorting. |
| `GET` | `/{id}` | Single site with nested panels. |
| `POST` | `/` | Create. Returns `201` with `Location` header. |
| `PUT` | `/{id}` | Update (route id must equal body id). |
| `DELETE` | `/{id}` | Cascade-deletes panels, motors, sensors. |
| `DELETE` | `/{id}/configured-pairing` | Revokes the site's configured SoC pairing: notifies the live SoC hub client with `PairingRevoked` (the device closes its WebSocket), drops the hub registration, deletes all `SolarPanels` for the site (cascade removes motors, sensors, tracking config, and instrumentation samples), and deletes the `SoCDevices` row when present. `204` on success, `404` if the site is unknown. |

## Solar panels (`/api/v1/solar-panels`)

Standard analyze + CRUD plus:

| Method | Path | Purpose |
| ------ | ---- | ------- |
| `POST` | `/{id}/move-to-optimum` | Triggers one optimisation pass for the panel. `204` on success, `404` if unknown, `409 Conflict` on validation/movement failure or when tracking is disabled. |
| `POST` | `/{id}/move-up` | Sends a panel-level `MoveUp` command to the paired SoC. Rate-limited to one move command per panel per second. |
| `POST` | `/{id}/move-down` | Sends a panel-level `MoveDown` command to the paired SoC. Rate-limited to one move command per panel per second. |
| `POST` | `/{id}/stop` | Sends a panel-level `Stop` command to the paired SoC. Not rate-limited so safety stops can pass through during cooldown. |
| `POST` | `/{id}/live-instrumentation` | Triggers a fresh SoC measurement via `ReadPanelInstrumentation` and returns nullable tilt/current values plus `timestampUtc`; does not read or persist `PanelInstrumentationSample` rows. Limited to one request per panel per second; returns `429 Too Many Requests` with `Retry-After` when exceeded. |
| `GET` | `/{solarPanelId}/tracking-configuration` | Read the per-panel tracking configuration (threshold, step duration, max steps, `enabled`). |
| `PUT` | `/{solarPanelId}/tracking-configuration` | Upsert the per-panel tracking configuration. The `enabled` flag controls automatic optimisation per panel. |

## Schedules and samples

| Method | Path | Purpose |
| ------ | ---- | ------- |
| `GET` | `/api/v1/solar-optimization-schedule` | Read the singleton optimization interval (minutes). |
| `PUT` | `/api/v1/solar-optimization-schedule` | Update the optimization interval. |
| `GET` | `/api/v1/panel-instrumentation-capture-schedule` | Read the singleton instrumentation capture interval (minutes). |
| `PUT` | `/api/v1/panel-instrumentation-capture-schedule` | Update the instrumentation capture interval. |
| `POST` | `/api/v1/panel-instrumentation-samples/analyze` | Filtered, paged read over the append-only sample table (no `GET /{id}`, no list endpoint). |

## SoC devices (`/api/v1/soc-devices`)

| Method | Path | Purpose |
| ------ | ---- | ------- |
| `GET` | `/` | List all devices (without tokens). |
| `GET` | `/{id}` | Single device (without token). |
| `DELETE` | `/{id}` | Revoke. The device cannot reconnect afterwards. |

Device provisioning happens exclusively through the pairing flow below; there is
no direct `POST /api/v1/soc-devices` endpoint.

## SoC device pairing (`/api/v1/soc-pairings`)

OAuth 2.0 Device Authorization Grant (RFC 8628) style flow. The SoC initiates
pairing, the operator approves it through the frontend, and the SoC retrieves its
token via polling.

| Method | Path | Auth | Purpose |
| ------ | ---- | ---- | ------- |
| `POST` | `/start` | anonymous | SoC requests a new pairing with a hardware manifest (`hardwareConfigurationGuid`, one `solarModuleGuid` per module, sensor and motor **type keys** such as `MPU6050` / `INA219` / `L298N` that must exist in the seeded `HardwareTypes` catalog). Returns `deviceCode`, `userCode`, `formattedUserCode`, `verificationUri` (`/pairings`), `intervalSeconds` (5), `expiresInSeconds` (600). Unknown types yield `400 Bad Request`. |
| `POST` | `/token` | anonymous | SoC polls with `{deviceCode}`. Response is always `200 OK` with `status` (`Pending` / `Approved` / `Expired` / `Denied`), the plaintext `token` on `Approved`, and the assigned `{solarPanelId, solarModuleGuid}` mappings. The backend consumes the approved pairing on first read. |
| `GET` | `/pending` | anonymous | Frontend lists currently pending pairings (`userCode`, `formattedUserCode`, `createdAt`, `expiresAt`, `hardwareConfigurationGuid`, `solarModuleCount`, and optional `matchedDevice`). Approved/denied pairings are not listed. |
| `POST` | `/{userCode}/approve` | anonymous | Frontend approves with `{installationSiteId, name}`. Creates a new `SoCDevice` or reissues the token for the existing disconnected device at that site, creates or links `SolarPanel` rows by module GUID, applies hardware from the manifest, hashes the token on `SoCDevices`, and stores the plaintext in `ProtectedIssuedToken` until the SoC polls `/token`. |
| `POST` | `/{userCode}/deny` | anonymous | Frontend denies a pending pairing. The SoC's next `/token` poll returns `status = Denied`. |

### Pairing persistence and behaviour

Pairing state is persisted in SQLite (`SoCDevicePairingRequests` via
`EfSoCDevicePairingStore`) so pending and approved-but-unpolled requests survive
a process restart on a single replica. Expiry sweeps use `ExpiresAtUtcTicks` so
SQLite can delete expired rows server-side without loading `DateTimeOffset`
columns. The issued bearer token is stored as an ASP.NET Data Protection
ciphertext (`ProtectedIssuedToken`) until the SoC's first successful `/token`
poll; long-term device credentials remain a SHA-256 hash on `SoCDevices.TokenHash`
only. Persist Data Protection keys on the same volume as the database
(`DataProtection:KeyDirectory`, default `/data/dataprotection-keys`); losing the
key ring makes existing protected pairing tokens undecryptable.
`ISoCConnectionRegistry` remains in-memory.

`ListPendingAsync` resolves matched devices with batched database reads (one
manifest lookup query, one device query, one site query per request). Device
approval persists the `SoCDevice` row and hardware manifest inside a single
SQLite transaction via `IUnitOfWork`. Pairings expire after 10 minutes regardless
of status.

Pending requests are matched back to an existing disconnected device only when
the submitted `HardwareConfigurationGuid` and exact `SolarModuleGuid` set resolve
to one persisted installation site; ambiguous or connected matches stay on the
normal manual approval path. When approving a request for a site that already
has the same `HardwareConfigurationGuid`, existing motor/sensor row values are
preserved for matching module GUIDs. If the configuration GUID differs,
existing hardware entries under that site are replaced from the submitted SoC
config. Sensor persistence intentionally stays on the minimal current schema;
I2C bus/channel/address details remain in the SoC config and manifest validation
rather than new database columns.

Approved pairings whose token is never polled disappear with the TTL; the
underlying `SoCDevice` then becomes orphaned and must be revoked by an operator.
The pairing endpoints are intentionally anonymous today; tightening them is a
tracked follow-up.
