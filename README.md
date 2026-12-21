![Cuphead Unlock FPS: the mod title beside a film strip with a bouncing ball](assets/cover.jpg)

# Cuphead Unlock FPS

**English** | [Português](README.pt-BR.md)

A mod that removes Cuphead's 60 FPS cap on Windows while keeping the game's original speed.

> **Status:** the code in the generated DLL has been validated, and the smoothing was tested in a simulation from 60 to 500 FPS. In a real session with the first version, the game ran at about 236 FPS. A full playthrough and a G-SYNC/FreeSync check are still pending.

## What the mod does

- **Unlocks the frame rate:** the game no longer stops at 60 FPS.
- **Keeps VSync off:** the mod turns it off at startup and keeps it off, even if the game option says otherwise. This lets G-SYNC or FreeSync pace the display.
- **Keeps the speed 1:1:** about 65 pieces of boss, projectile and effect code counted frames and would speed up at high FPS. They now follow the original pace of 60 steps per second.
- **Smooths movement:** characters, shots and enemies move on every rendered frame. Collisions are still calculated as in the original game.
- **Unlocks code-driven animation:** about 20 movements held to 12 or 24 frames per second, such as rotations, bobbing and the credits, now update on every frame.

**What it does not do:** the hand-drawn art still plays at about 24 drawings per second. The mod does not create new drawings in between. It also cannot switch G-SYNC or FreeSync on, because that setting belongs to the graphics driver and the monitor. See [G-SYNC and FreeSync](#g-sync-and-freesync).

## Tutorial

This repository contains no game files. You generate the DLL from your own copy of Cuphead.

### 1. Set up the tools

On Windows, open PowerShell as administrator, install WSL with Ubuntu 24.04, and restart if asked:

```powershell
wsl --install -d Ubuntu-24.04
```

Then, in the Ubuntu terminal:

```bash
sudo apt update
sudo apt install -y git curl unzip dotnet-sdk-8.0 mono-complete
```

### 2. Download the project

```bash
git clone https://github.com/Vevo999/Cuphead-Unlock-FPS.git
cd Cuphead-Unlock-FPS
```

You can also use **Code > Download ZIP** on the project page.

### 3. Generate the DLL

In Steam, right-click Cuphead and choose **Manage > Browse local files** to find the game folder. In WSL, `C:\` becomes `/mnt/c/`:

```bash
./build.sh "/mnt/c/Program Files (x86)/Steam/steamapps/common/Cuphead/Cuphead_Data/Managed"
```

The `Assembly-CSharp.dll` used must be the **original**. If the mod is already installed, pass the backup as the second argument:

```bash
M="/mnt/c/Program Files (x86)/Steam/steamapps/common/Cuphead/Cuphead_Data/Managed"
./build.sh "$M" "$M/Assembly-CSharp.dll.bak"
```

The result is `build/out/Assembly-CSharp.dll`.

### 4. Install

1. Close the game.
2. In `Cuphead_Data\Managed`, rename `Assembly-CSharp.dll` to `Assembly-CSharp.dll.bak`.
3. Copy the generated DLL into that folder. In the Ubuntu terminal, `explorer.exe build/out` opens the folder it is in.
4. Start the game. The mod already turns VSync off.

## G-SYNC and FreeSync

First turn on G-SYNC, FreeSync or Adaptive-Sync in the monitor's own menu, if it has that option.

**NVIDIA:** in the NVIDIA Control Panel, open **Display > Set up G-SYNC**, check **Enable G-SYNC, G-SYNC Compatible** and choose **Enable for windowed and full screen mode**. Cuphead's fullscreen is a borderless window by default, so the fullscreen-only mode may not work.

**AMD:** in AMD Software, search for **Display**, open the display settings and turn on **AMD FreeSync**. In **Gaming > Games > Cuphead**, FreeSync can also be set for this game only.

**Limit the FPS:** G-SYNC and FreeSync only work inside the monitor's range. With VSync off, going above the refresh rate brings tearing back. The mod sets no limit, so use the driver's limiter or RivaTuner (RTSS) and stay at least 3 FPS below the monitor, such as 141 FPS at 144 Hz. In the NVIDIA Control Panel, the option is **Manage 3D settings > Max Frame Rate**.

**Exclusive fullscreen (optional, not tested with this mod):** in Steam, open **Properties > Launch Options** for Cuphead and enter:

```text
-window-mode exclusive
```

With VSync off, slight tearing can still appear when the frame time varies.

### Uninstall

Delete the new `Assembly-CSharp.dll` and rename `Assembly-CSharp.dll.bak` back to `Assembly-CSharp.dll`. Verifying the game files in Steam also restores the original.

## Troubleshooting

- **The game stays at the monitor's refresh rate:** check whether VSync or an FPS limit is forced in your graphics driver's control panel.
- **The VSync option goes back to off:** this is expected. The mod keeps it off.
- **The generator stops with an error:** the DLL is already modified or comes from another game version. The mod targets the Unity 2017.4.9 version.
- **The mod disappeared after an update:** Steam restored the original DLL. Generate the mod again from it.

## Code layout

- `src/Helper/CupheadFps.cs`: movement smoothing and the 60 Hz pace, and VSync kept off, embedded in the final DLL.
- `src/Patcher/Program.cs`: applies the changes with Mono.Cecil.
- `build.sh`: compiles, patches and merges everything.

## Credits

Cuphead, its characters and its art belong to [Studio MDHR](https://studiomdhr.com). This repository does not include them. This is an unofficial fan mod, not affiliated with or endorsed by the studio. Please support the creators by buying the game.
