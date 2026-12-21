![Cuphead Unlock FPS: Cuphead and Mugman beside the mod title](assets/cover.jpg)

# Cuphead Unlock FPS

**English** | [Português](README.pt-BR.md)

A mod that removes Cuphead's 60 FPS cap on Windows and on Linux through Proton, while keeping the game's original speed.

> **Status:** both installers were tested with the real game file. The smoothing was tested in a simulation from 60 to 500 FPS, and the first version ran at about 236 FPS in a real session on Windows. A full playthrough, a G-SYNC/FreeSync check and playing through Proton or on a Steam Deck are still untested.

## What the mod does

- **Unlocks the frame rate:** the game no longer stops at 60 FPS.
- **Keeps VSync off:** the mod turns it off at startup and keeps it off, even if the game option says otherwise. This lets G-SYNC or FreeSync pace the display.
- **Keeps the speed 1:1:** about 65 pieces of boss, projectile and effect code counted frames and would speed up at high FPS. They now follow the original pace of 60 steps per second.
- **Smooths movement:** characters, shots and enemies move on every rendered frame. Collisions are still calculated as in the original game.
- **Unlocks code-driven animation:** about 20 movements held to 12 or 24 frames per second, such as rotations, bobbing and the credits, now update on every frame.

**What it does not do:** the hand-drawn art still plays at about 24 drawings per second. The mod does not create new drawings in between. It also cannot switch G-SYNC or FreeSync on, because that setting belongs to the graphics driver and the monitor. See [G-SYNC and FreeSync](#g-sync-and-freesync).

## Install on Windows

You need Cuphead on Windows 10 or 11. There is nothing else to install.

1. Close Cuphead.
2. Download **[CupheadUnlockFPS.exe](https://github.com/Vevo999/Cuphead-Unlock-FPS/releases/latest/download/CupheadUnlockFPS.exe)**.
3. Open it. It finds the Steam copy of the game by itself. If it does not, click **Change...** and choose the folder that contains `Cuphead.exe`.
4. Click **Install mod**, wait for the "Done!" message and start the game normally.

Windows may show a blue "Windows protected your PC" warning, because the program has no paid digital signature. To continue, click **More info > Run anyway**. The program is built by GitHub from the code on this page, and the [release page](https://github.com/Vevo999/Cuphead-Unlock-FPS/releases/latest) lists its SHA-256 checksum.

## Install on Linux and Steam Deck

Cuphead has no native Linux version. These steps are for the Windows version running through Steam and Proton, on 64-bit (x86-64) systems. On Steam Deck, switch to Desktop Mode first.

1. Close Cuphead.
2. Open a terminal (Konsole on Steam Deck), paste this and press Enter:

```bash
curl -fL -o ~/cuphead-unlock-fps https://github.com/Vevo999/Cuphead-Unlock-FPS/releases/latest/download/cuphead-unlock-fps-linux && chmod +x ~/cuphead-unlock-fps && ~/cuphead-unlock-fps
```

3. Type `1` and press Enter to install. Then start the game from Steam as usual.

If the game is not found, the program asks for the folder. In Steam, **Manage > Browse local files** shows it.

## Uninstall

Open the same program again and choose **Remove mod**. On Linux, run `~/cuphead-unlock-fps` and type `2`. The original file comes back from the copy saved during installation. **Verify integrity of game files** in Steam also restores it.

## G-SYNC and FreeSync

First turn on G-SYNC, FreeSync or Adaptive-Sync in the monitor's own menu, if it has that option.

**NVIDIA:** in the NVIDIA Control Panel, open **Display > Set up G-SYNC**, check **Enable G-SYNC, G-SYNC Compatible** and choose **Enable for windowed and full screen mode**. Cuphead's fullscreen is a borderless window by default, so the fullscreen-only mode may not work.

**AMD:** in AMD Software, search for **Display**, open the display settings and turn on **AMD FreeSync**. In **Gaming > Games > Cuphead**, FreeSync can also be set for this game only.

**Limit the FPS:** G-SYNC and FreeSync only work inside the monitor's range. With VSync off, going above the refresh rate brings tearing back. The mod sets no limit, so use the driver's limiter or RivaTuner (RTSS) and stay at least 3 FPS below the monitor, such as 141 FPS at 144 Hz. In the NVIDIA Control Panel, the option is **Manage 3D settings > Max Frame Rate**.

**Linux:** variable refresh rate is set in the desktop's display settings. On Steam Deck, the frame limit in the quick access menu still applies.

**Exclusive fullscreen (Windows, optional, not tested with this mod):** in Steam, open **Properties > Launch Options** for Cuphead and enter:

```text
-window-mode exclusive
```

With VSync off, slight tearing can still appear when the frame time varies.

## Troubleshooting

- **The game stays at the monitor's refresh rate:** check whether VSync or an FPS limit is forced in your graphics driver's control panel.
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

- `src/Helper`: movement smoothing, the 60 Hz pace and VSync kept off. It is merged into the game's own DLL during installation.
- `src/Installer`: finds the game, makes the backup, applies the changes with Mono.Cecil and ILRepack, and undoes them.
- `src/Stubs`: signatures of the few Unity and game types the helper uses, with no implementation.
- `test/smoke.sh`: the installer check that GitHub runs on Windows and Linux.

## Credits

Cuphead, its characters and its art belong to [Studio MDHR](https://studiomdhr.com). The cover uses the studio's official art, only to identify the game, and will be removed if the studio asks. This repository contains no other game files. This is an unofficial fan mod, not affiliated with or endorsed by the studio. Please support the creators by buying the game.

The installer uses [Mono.Cecil](https://github.com/jbevain/cecil), [ILRepack](https://github.com/gluck/il-repack) and, on Linux, [.NET](https://github.com/dotnet/runtime). See [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).
