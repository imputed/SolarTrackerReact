# SolarTracker.SoCInterface

Nativer .NET 10 Worker, der direkt auf der SoC-Hardware (z. B. Raspberry Pi) laeuft und
ueber SignalR mit dem Backend kommuniziert. Im Gegensatz zu Backend und Frontend wird
dieser Worker **nicht** containerisiert: Reproduzierbarkeit kommt vom self-contained
Publish und einer systemd-Unit.

## Architektur in Stichpunkten

- Ein Projekt, vier Ordner-basierte DDD-Schichten (`Domain/`, `Application/`,
  `Infrastructure/`, `Presentation/`).
- Hardware-nahe Ports (`ILinearMotorActuator`, `ITiltSensor`, `IStepClock`) leben in
  `Domain/Abstractions/` und werden in `Infrastructure/Hardware/` durch reale GPIO- und
  in-Process-Fake-Adapter implementiert.
- Closed-Loop-Iteration als **stateless Domain Service** (`ClosedLoopMoveCoordinator`).
- Wire-Contracts und Hub-Method-Konstanten kommen per MSBuild Compile-Link aus
  `SolarTracker.Backend/SolarTracker.Application/Realtime/` – keine Duplikate.

## Voraussetzungen

- .NET 10 SDK (Build-Maschine)
- Ziel-SoC mit `linux-arm64` (Raspberry Pi 4/5, Pi 3 64-bit) oder `linux-arm` (Pi 3 32-bit)
- Laufendes Backend mit aktivierter SignalR-Authentifizierung (siehe Repository-Root-README)

## Geraete-Token ausstellen

Pro physischer SoC genau **einmal** ausfuehren – der Klartext-Token wird nur bei der
Erstellung zurueckgegeben.

```bash
curl -X POST http://<backend-host>:8080/api/v1/soc-devices \
  -H "Content-Type: application/json" \
  -d '{"installationSiteId": 1, "name": "pi-northsite"}'
```

Antwort:

```json
{
  "id": 7,
  "installationSiteId": 1,
  "name": "pi-northsite",
  "createdAt": "2026-05-13T10:00:00Z",
  "token": "soc_eyJ..."
}
```

Den `token` sicher transportieren (z. B. ueber `ssh`), als
`SoCInterface__DeviceToken` in `/etc/solartracker-soc.env` ablegen und die Datei mit
`chmod 600` schuetzen.

## Native publishen

Vom Repository-Root:

```bash
dotnet publish SolarTracker.SoCInterface/SolarTracker.SoCInterface/SolarTracker.SoCInterface.csproj \
  -c Release \
  -r linux-arm64 \
  --self-contained true \
  -o ./publish
```

Fuer 32-Bit-Raspberry-Pi-Systeme `-r linux-arm` einsetzen. Das Resultat in
`./publish` per `scp` oder `rsync` nach `/opt/solartracker-soc/` auf dem Geraet
ablegen.

## Als systemd-Service installieren

Die Unit-Vorlage liegt unter
[`deployment/solartracker-soc.service`](deployment/solartracker-soc.service).

```bash
sudo install -m 0755 -d /opt/solartracker-soc
sudo rsync -a ./publish/ /opt/solartracker-soc/
sudo useradd -r -s /usr/sbin/nologin solartracker || true
sudo usermod -aG gpio solartracker
sudo install -m 0644 SolarTracker.SoCInterface/deployment/solartracker-soc.service \
  /etc/systemd/system/solartracker-soc.service
sudo install -m 0600 /dev/stdin /etc/solartracker-soc.env <<'EOF'
SoCInterface__BackendUrl=http://solartracker-backend.local:8080
SoCInterface__DeviceToken=soc_eyJ...
SoCInterface__Mode=Real
EOF
sudo systemctl daemon-reload
sudo systemctl enable --now solartracker-soc.service
```

Status pruefen:

```bash
systemctl status solartracker-soc.service
journalctl -u solartracker-soc.service -f
```

## Konfiguration

| Variable                       | Pflicht | Zweck                                                                 |
| ------------------------------ | ------- | --------------------------------------------------------------------- |
| `SoCInterface__BackendUrl`     | ja      | Basis-URL des Backends (Format: `http://host:port`, ohne Pfad)        |
| `SoCInterface__DeviceToken`    | ja      | Bearer-Token aus `POST /api/v1/soc-devices` (einmalig zurueckgegeben) |
| `SoCInterface__Mode`           | nein    | `Real` (GPIO) oder `Fake` (Standard, simuliert in-process)            |
| `Logging__LogLevel__Default`   | nein    | Standard-Log-Level des Workers                                        |

Lokale Entwicklung kann das User-Secrets-Store des Projekts nutzen
(`dotnet user-secrets set "SoCInterface:DeviceToken" "soc_..." --project SolarTracker.SoCInterface`).
Der Token darf nie im Repository landen.

## Lokale Entwicklung

```bash
# Backend in Fake-Mode starten (siehe Root-README)
dotnet user-secrets set "SoCInterface:DeviceToken" "soc_dev_token" \
  --project SolarTracker.SoCInterface/SolarTracker.SoCInterface
dotnet run --project SolarTracker.SoCInterface/SolarTracker.SoCInterface
```

`SoCInterface:Mode` steht im `appsettings.json` bereits auf `Fake`, sodass der Worker
auf einer Entwicklungsmaschine ohne `System.Device.Gpio`-Treiber laeuft.

## Tests

Vom Repository-Root:

```bash
dotnet test SolarTracker.SoCInterface/SolarTracker.SoCInterface.slnx
```

Tests sind reine Unit-Tests (xUnit + Moq); GPIO, `HubConnection` und das Dateisystem
werden ausschliesslich ueber Test-Doubles angesprochen.
