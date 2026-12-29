![Cuphead Unlock FPS: Cuphead and Mugman beside the mod title](assets/cover.jpg)

# Cuphead Unlock FPS

**English** | [Português](README.pt-BR.md)

A mod that removes Cuphead's 60 FPS cap on Windows and on Linux through Proton, while keeping the game's original speed.

## Choose your version

| | FPS-only | Ultrawide |
| --- | --- | --- |
| **Your screen** | 16:9 (1920x1080, 2560x1440, 3840x2160) | 21:9 or 32:9 (3440x1440, 5120x1440) |
| **Windows** | [Download the installer](https://github.com/Vevo999/Cuphead-Unlock-FPS/raw/main/download/CupheadUnlockFPS.exe) | [Download the installer](https://github.com/Vevo999/Cuphead-Unlock-FPS/raw/main/ultrawide/download/CupheadUnlockFPS-Ultrawide.exe) |
| **Linux and Steam Deck** | [Install command](#install-on-linux-and-steam-deck) | [Install command](ultrawide/README.md#install-on-linux-and-steam-deck) |
| **Tutorial** | [This page](#install-on-windows) | [Short version](#ultrawide-tutorial) or [full page](ultrawide/README.md) |
| **Steam guide** | [Open the guide](https://steamcommunity.com/sharedfiles/filedetails/?id=3860812272) | [Open the guide](https://steamcommunity.com/sharedfiles/filedetails/?id=3865295653) |

The ultrawide version includes everything here and also fills the sides without stretching or cropping. It has not been confirmed in the running game yet. Install only one of the two.

> **Status of the FPS-only version:** both installers were tested with the real game file. The smoothing was tested in a simulation from 30 to 500 FPS, and the first version ran at about 236 FPS in a real session on Windows. A full playthrough, the FPS limit inside the game, a G-SYNC/FreeSync check and playing through Proton or on a Steam Deck are still untested.

## What the mod does

- **Unlocks the frame rate:** the game no longer stops at 60 FPS. It runs 5% below your monitor's refresh rate, whatever that rate is. See [The FPS limit](#the-fps-limit).
- **Keeps VSync off:** the mod turns it off at startup and keeps it off, even if the game option says otherwise. This lets G-SYNC or FreeSync pace the display.
- **Keeps the speed 1:1:** about 65 pieces of boss, projectile and effect code counted frames and would speed up at high FPS. They now follow the original pace of 60 steps per second.
- **Smooths movement:** characters, shots and enemies move on every rendered frame. Collisions are still calculated as in the original game.
- **Unlocks code-driven animation:** about 20 movements held to 12 or 24 frames per second, such as rotations, bobbing and the credits, now update on every frame.

**What it does not do:** the hand-drawn art still plays at about 24 drawings per second. The mod does not create new drawings in between. It also cannot switch G-SYNC or FreeSync on, because that setting belongs to the graphics driver and the monitor. See [G-SYNC and FreeSync](#g-sync-and-freesync).

## Install on Windows

You need Cuphead on Windows 10 or 11. There is nothing else to install.

1. Close Cuphead.
2. Download **[CupheadUnlockFPS.exe](https://github.com/Vevo999/Cuphead-Unlock-FPS/raw/main/download/CupheadUnlockFPS.exe)**.
3. Open it. It finds the Steam copy of the game by itself. If it does not, click **Change...** and choose the folder that contains `Cuphead.exe`.
4. Click **Install mod**, wait for the "Done!" message and start the game normally.

Windows may show a blue "Windows protected your PC" warning, because the program has no paid digital signature. To continue, click **More info > Run anyway**. The program is built from the code on this page and tested by GitHub on Windows after each change. Its SHA-256 checksum is in [SHA256SUMS.txt](download/SHA256SUMS.txt).

## Install on Linux and Steam Deck

Cuphead has no native Linux version. These steps are for the Windows version running through Steam and Proton, on 64-bit (x86-64) systems. On Steam Deck, switch to Desktop Mode first.

1. Close Cuphead.
2. Open a terminal (Konsole on Steam Deck), paste this and press Enter:

```bash
curl -fL -o ~/cuphead-unlock-fps https://github.com/Vevo999/Cuphead-Unlock-FPS/raw/main/download/cuphead-unlock-fps-linux && chmod +x ~/cuphead-unlock-fps && ~/cuphead-unlock-fps
```

3. Type `1` and press Enter to install. Then start the game from Steam as usual.

If the game is not found, the program asks for the folder. In Steam, **Manage > Browse local files** shows it.

## Ultrawide tutorial

For 21:9 and 32:9 screens. If you already use the FPS-only version, you do not need to remove it first.

**On Windows:**

1. Close Cuphead.
2. Download **[CupheadUnlockFPS-Ultrawide.exe](https://github.com/Vevo999/Cuphead-Unlock-FPS/raw/main/ultrawide/download/CupheadUnlockFPS-Ultrawide.exe)** and open it.
3. Click **Install mod** (or **Install again**, if you already use the FPS-only version) and wait for the "Done!" message.
4. Start the game and choose your screen's own resolution in the options, such as 3440x1440.

**On Linux:** close Cuphead, paste this into a terminal, press Enter and type `1`. Then start the game from Steam and choose your screen's resolution.

```bash
curl -fL -o ~/cuphead-unlock-fps-ultrawide https://github.com/Vevo999/Cuphead-Unlock-FPS/raw/main/ultrawide/download/cuphead-unlock-fps-ultrawide-linux && chmod +x ~/cuphead-unlock-fps-ultrawide && ~/cuphead-unlock-fps-ultrawide
```

**What you will see:** the picture keeps its original height and shape, and the camera opens to the sides. The sides show extra scenery, then the same drawings going on, or their mirror image in some parts. Story scenes fill the sides too. The title, menus and shops stay 16:9 with a soft dark border.

The [full ultrawide tutorial](ultrawide/README.md) has the [stage-by-stage list](ultrawide/README.md#stage-by-stage), [what changes while you play](ultrawide/README.md#what-changes-while-you-play), [how to try it on a 16:9 screen](ultrawide/README.md#try-it-on-a-169-screen) and [how to switch versions or uninstall](ultrawide/README.md#switch-versions-or-uninstall).

## Uninstall

Open the same program again and choose **Remove mod**. On Linux, run `~/cuphead-unlock-fps` and type `2`. The original file comes back from the copy saved during installation. **Verify integrity of game files** in Steam also restores it.

## The FPS limit

G-SYNC and FreeSync make the monitor wait for each frame, but only up to its maximum refresh rate. If the game goes above that, they stop working and the image tears. The mod keeps the game 5% below the limit, so they stay active.

The mod reads the refresh rate of the monitor the game is on and rounds the limit down:

| Monitor | FPS limit |
| --- | --- |
| 60 Hz | 57 |
| 75 Hz | 71 |
| 120 Hz | 114 |
| 144 Hz | 136 |
| 165 Hz | 156 |
| 240 Hz | 228 |
| 360 Hz | 342 |

It checks again every second, so the limit follows the game to another monitor and adapts if the rate changes. The game speed stays the same at any limit, even below 60 FPS.

**How it works:** the mod has its own frame limiter, because Unity's built-in one is not made for this. Each frame is scheduled from the previous one, right before it is shown. The mod waits on a high resolution Windows timer and finishes the last fraction of a millisecond with a precise clock. This keeps the time between frames even, which matters as much as the FPS number.

**Measured:** in an automatic test on Windows, outside the game, 97% to 98% of the frames came within 0.1 ms of the ideal time, with limits from 57 to 342 FPS. It has not been compared with RivaTuner or Special K inside the game yet.

**Use only one limiter.** Turn off the limit for Cuphead in RivaTuner (RTSS), Special K and the graphics driver, or set it above the values in the table. Two limiters at similar values can make the pacing uneven.

## G-SYNC and FreeSync

First turn on G-SYNC, FreeSync or Adaptive-Sync in the monitor's own menu, if it has that option.

**NVIDIA:** in the NVIDIA Control Panel, open **Display > Set up G-SYNC**, check **Enable G-SYNC, G-SYNC Compatible** and choose **Enable for windowed and full screen mode**. Cuphead's fullscreen is a borderless window by default, so the fullscreen-only mode may not work.

**AMD:** in AMD Software, search for **Display**, open the display settings and turn on **AMD FreeSync**. In **Gaming > Games > Cuphead**, FreeSync can also be set for this game only.

**Linux:** variable refresh rate is set in the desktop's display settings. On Steam Deck, the frame limit in the quick access menu still applies.

**Exclusive fullscreen (Windows, optional, not tested with this mod):** in Steam, open **Properties > Launch Options** for Cuphead and enter:

```text
-window-mode exclusive
```

With VSync off, slight tearing can still appear when the frame time varies.

## Troubleshooting

- **The FPS is a little below the monitor's refresh rate:** this is expected. See [The FPS limit](#the-fps-limit).
- **The FPS does not match the table:** check whether another program or the graphics driver also limits it, and whether Windows is set to the monitor's full refresh rate.
- **The VSync option goes back to off:** this is expected. The mod keeps it off.
- **"This game version is not supported":** the game file comes from another version or was changed by another mod. The mod targets the Unity 2017.4.9 version. Verify the game files in Steam and try again.
- **"The game file could not be changed":** close Cuphead completely and try again.
- **The mod disappeared after an update:** Steam restored the original file. Open the program and install again.

## For developers

Players do not need this part. With the .NET 8 SDK on Windows or Linux, and without any game file:

```bash
dotnet build src/Installer -c Release -f net472      # Windows program
dotnet publish src/Installer -c Release -f net8.0    # Linux program
```

- `src/Helper`: movement smoothing, the 60 Hz pace, the frame limiter and VSync kept off. It is merged into the game's own DLL during installation.
- `src/Installer`: finds the game, makes the backup, applies the changes with Mono.Cecil and ILRepack, and undoes them.
- `src/Stubs`: signatures of the few Unity and game types the helper uses, with no implementation.
- `test/Pacing`: measures how even the frame limiter is, outside the game.
- `test/smoke.sh`: the installer check that GitHub runs on Windows and Linux.

## Credits

Cuphead, its characters and its art belong to [Studio MDHR](https://studiomdhr.com). The cover uses the studio's official art, only to identify the game. This repository contains no other game files. This is an unofficial fan mod, not affiliated with or endorsed by the studio. Please support the creators by buying the game.

The installer uses [Mono.Cecil](https://github.com/jbevain/cecil), [ILRepack](https://github.com/gluck/il-repack) and, on Linux, [.NET](https://github.com/dotnet/runtime). See [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).
