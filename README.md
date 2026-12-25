<p align="center">
  <img src="Blinkshot/Resources/drawable/Player.png" alt="Blinkshot Player" width="128" height="128" />
</p>

<h1 align="center">Blinkshot</h1>

<p align="center">
  Fast-paced top-down 2D Android arena game — dodge bullets, outrun lasers, and dash right through danger. Built in C# with .NET for Android (<code>net11.0-android</code>) and SQLite.
</p>

## Sprites

<p align="center">
  <table>
    <tr>
      <td align="center"><img src="Blinkshot/Resources/drawable/Player.png" width="64" height="64" alt="Player" /><br /><strong>Player</strong></td>
      <td align="center"><img src="Blinkshot/Resources/drawable/Pistoleer.png" width="64" height="64" alt="Pistoleer" /><br /><strong>Pistoleer</strong></td>
      <td align="center"><img src="Blinkshot/Resources/drawable/RailGunner.png" width="64" height="64" alt="Railgunner" /><br /><strong>Railgunner</strong></td>
      <td align="center"><img src="Blinkshot/Resources/drawable/Rammer.png" width="64" height="64" alt="Rammer" /><br /><strong>Rammer</strong></td>
      <td align="center"><img src="Blinkshot/Resources/drawable/Projectile.png" width="48" height="48" alt="Projectile" /><br /><strong>Projectile</strong></td>
    </tr>
  </table>
</p>

## Features

- **Virtual Joystick Movement** — Smooth analog movement driven by an on-screen joystick.
- **Dash with i-Frames** — Tap with a second finger to dash through incoming danger and eliminate enemies on contact.
- **Three Enemy Types**
  - **Pistoleer** — Tracks the player and fires projectiles.
  - **Railgunner** — Locks on with a targeting line, then fires a high-speed laser beam.
  - **Rammer** — Relentlessly chases the player across the arena.
- **Persistent Stats** — Kills and deaths are saved per device using SQLite (`Blinkshot.DB`), automatically saved on pause and exit.
- **Start & Pause Menus** — Built-in start, pause, resume, and save-and-quit controls.
- **Break Reminder Timer** — 30-minute countdown timer with an Android notification reminder.

## Requirements

- **OS:** Android 7.0+ (API 24+)
- **For prebuilt releases:** Download the latest APK from [Releases](https://github.com/BenSabah/Blinkshot/releases) and install it on your device.
- **For building from source:** [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0) with the `android` workload (`dotnet workload install android`) and the Android SDK.

## Building from Source

### Visual Studio

1. Open `Blinkshot.sln` in Visual Studio.
2. Restore NuGet packages (`sqlite-net-pcl`, `Xamarin.AndroidX.AppCompat`, `Xamarin.Google.Android.Material`).
3. Set the configuration to **Release** and platform to **Any CPU**.
4. Select an Android emulator or device (API 24+) and build/deploy.

### Command Line (.NET CLI)

```powershell
dotnet workload install android
dotnet publish Blinkshot/Blinkshot.csproj -f net11.0-android -c Release -p:AndroidPackageFormat=apk
```

## Releases (CI/CD)

This repository uses GitHub Actions ([`.github/workflows/release.yml`](.github/workflows/release.yml)):

- Triggering **workflow_dispatch** builds a signed Release APK and uploads it as a workflow artifact.
- Pushing an annotated version tag matching `v*` (for example `v1.0.0`) builds the Release APK and publishes a GitHub Release with generated release notes:

```powershell
git tag -a v1.0.0 -m "v1.0.0: Initial release"
git push github v1.0.0
```
