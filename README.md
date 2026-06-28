# SensorPulse

Minimalistische Windows-App zur Überwachung von CPU, GPU, RAM, Festplatte, Netzwerk und Lüftern — mit Live-FPS-Overlay.

## Funktionen

- **CPU / GPU / RAM**: Temperatur und Auslastung mit Minimum, Durchschnitt und Maximum
- **Festplatte, Netzwerk, Lüfter**: Zusätzliche Sensoren (falls verfügbar)
- **Verlaufsdiagramme**: Letzte 1–30 Minuten (einstellbar)
- **FPS-Overlay**: Transparent, verschiebbar, konfigurierbar (Transparenz, Schrift, Hotkey)
- **System-Tray**: Minimieren, Tooltip mit Live-Werten, Overlay per Kontextmenü
- **Warnungen**: Schwellenwerte für CPU/GPU-Temperatur und RAM
- **Sprache**: Deutsch / Englisch
- **Design**: Dunkel / Hell
- **Autostart**: Optional mit Windows starten
- **Auto-Updater**: Prüft täglich auf neue Versionen und installiert Updates automatisch

## Voraussetzungen

- Windows 10/11 (64-bit)
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (nur zum Entwickeln)
- Administrator-Rechte (UAC) für Hardware-Sensoren

## Schnellstart (Entwicklung)

```powershell
cd SnsorPulse
dotnet run
```

## Release veröffentlichen

```powershell
.\release.ps1 -ReleaseNotes "Deine Änderungen"
```

Optional mit neuer Version:

```powershell
.\release.ps1 -Version "1.0.1" -ReleaseNotes "Bugfixes"
```

Das Skript baut die EXE, den **Installer** (`SensorPulse-Setup.exe`), `update-manifest.json`, pusht nach GitHub und erstellt ein Release unter [GERMANFOXY/SensorPulse](https://github.com/GERMANFOXY/SensorPulse/releases).

Nur lokal bauen:

```powershell
.\publish.ps1              # portable EXE
.\build-installer.ps1    # EXE + Setup-Installer
```

## Installation (Nutzer)

1. **`SensorPulse-Setup.exe`** von GitHub Releases herunterladen
2. Setup starten (Admin-Rechte erforderlich)
3. **Installationsordner wählen** (Standard: `C:\Program Files\SensorPulse`)
4. Optional: Desktop-Verknüpfung, App nach Installation starten

Deinstallation über **Windows → Installierte Apps**. Einstellungen bleiben unter `%AppData%\SensorPulse` erhalten.

Alternativ weiterhin die portable **`SensorPulse.exe`** ohne Installer nutzen.

## Auto-Updater

Die Manifest-URL ist in `SnsorPulse\Services\UpdateConfig.cs` hinterlegt und zeigt auf die GitHub-Releases. Nutzer können sie in den Einstellungen überschreiben.

## Hinweise

- Auf AMD Ryzen wird **LibreHardwareMonitor 0.9.6** mit **PawnIO** verwendet (Windows blockiert den alten WinRing0-Treiber).
- **CPU-Temperatur (AMD/Intel):** In der App auf **„PawnIO installieren“** klicken (einmalig) oder manuell von [GitHub](https://github.com/namazso/PawnIO.Setup/releases). Danach SensorPulse neu starten.
- Windows Defender kann Treiber blockieren — ggf. Ausnahme für den Installationsordner setzen.
- FPS-Anzeige misst die Desktop-Bildwiederholrate (Compositor), nicht spielinterne FPS.
- RAM-Temperatur wird nur angezeigt, wenn Sensoren vorhanden sind.

## Datenschutz

Siehe [PRIVACY.md](PRIVACY.md) — keine Telemetrie, keine Cloud.

## Lizenz

MIT — siehe [LICENSE](LICENSE)
