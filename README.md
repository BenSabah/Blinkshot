# Blinkshot

A top-down 2D Android arena game built with C# and Xamarin.Android. Move with an on-screen joystick, dodge projectiles and lasers, dash through danger with invincibility frames, and survive against three distinct enemy types.

## Features

- **Virtual Joystick Movement:** Smooth analog movement with a dedicated on-screen joystick.
- **Dash Ability:** Quick dash with invincibility frames (i-frames) to dodge incoming attacks and take down enemies.
- **Enemy Types:**
  - **Pistoleer** — tracks the player and fires projectiles.
  - **Railgunner** — locks on and fires a high-speed laser beam.
  - **Rammer** — rushes directly toward the player.
- **Persistent Stats:** Kills and deaths are saved locally per device using SQLite (`Blinkshot.DB`).
- **Start & Pause Menus:** Built-in start, pause, resume, and save-and-quit controls.
- **Break Reminder Timer:** In-game countdown timer that sends an Android notification when it expires.

## Project Structure

```text
Blinkshot.sln
Blinkshot/
├── MainActivity.cs              # Activity lifecycle, UI, menus, SQLite stats, timer & notifications
├── Constants.cs                 # Default joystick position and level spawn settings
├── UserData.cs                  # SQLite model for kills/deaths
├── Utils.cs                     # Helper utilities
├── Vector.cs                    # 2D vector and angle math
├── Animations/
│   ├── MovementView.cs          # Main game surface/loop
│   ├── Joystick.cs              # On-screen joystick input
│   ├── AbilityHandler.cs        # Dash/ability handling
│   ├── Player.cs                # Player entity
│   ├── Enemy.cs                 # Base enemy class
│   ├── EnemyPistoleer.cs        # Projectile enemy
│   ├── EnemyRailgunner.cs       # Laser enemy
│   ├── EnemyRammer.cs           # Chaser enemy
│   ├── PistoleerProjectile.cs   # Enemy bullet entity
│   ├── Laser.cs                 # Railgunner beam entity
│   ├── Sprite.cs                # Base sprite
│   └── ControlledSprite.cs      # Input-controlled sprite
├── Properties/
│   ├── AndroidManifest.xml      # Package: com.companyname.blinkshot (min SDK 21, target SDK 31)
│   └── AssemblyInfo.cs
└── Resources/                   # Sprites, layouts, icons, and strings
```

## Tech Stack & Requirements

- **Language:** C#
- **Framework:** Xamarin.Android (`TargetFrameworkVersion` v12.0)
- **Android SDK:** Min API 21 (Android 5.0), Target API 31 (Android 12)
- **Storage:** SQLite (`sqlite-net-pcl`)
- **IDE:** Visual Studio 2022 with the *Mobile development with .NET* (Xamarin) workload

## Building & Running

1. Open `Blinkshot.sln` in Visual Studio.
2. Restore NuGet packages.
3. Select an Android emulator or connected device (API 21+).
4. Build and deploy (`Debug` or `Release`, `Any CPU`).
