# Switch Display

A Windows 11 desktop app for choosing which connected monitors to use. Select any combination of screens and click **Apply selection**. For example, turn on 1 and 3 and leave 2 off to extend your desktop across just those two screens.

[Download the desktop shortcut icon (.ico)](https://raw.githubusercontent.com/AKralani/SwitchDisplay/main/assets/Monitors.ico)

## Build and run

Use 64-bit Windows with the .NET Framework 4.x compiler and WPF installed. No NuGet packages are needed. From PowerShell in the project folder, run

```powershell
.\build.ps1
.\SwitchDisplay.exe
```

Close any running copy before rebuilding.

## Using the app

- Monitor cards show the proposed selection. At least one screen must remain selected.
- Click **Keep changes** within 20 seconds or the app will attempt to restore the previous layout. Press Esc during the countdown to revert immediately.
- Click **Refresh** after plugging in or unplugging a monitor. This resets pending selections. Numbers are assigned by the app and may change or differ from Windows Settings.
- Off removes a monitor from the Windows desktop. It does not control the monitor's physical power.
- Windows and the graphics driver determine which combinations, resolutions and arrangements are available.

## Validate display combinations

On a local Windows desktop, run the following in PowerShell from the project folder.

```powershell
.\check.ps1
Start-Process .\Probe.exe -Wait
Get-Content .\check.txt
```

The probe asks Windows to validate each nonempty subset of detected monitors without applying it. The number of checks doubles with each extra monitor. Validation does not test live switching or rollback. The local report includes monitor names and is excluded from Git.
