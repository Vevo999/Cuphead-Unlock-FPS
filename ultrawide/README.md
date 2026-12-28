![Cuphead Unlock FPS Ultrawide: the mod title beside Cuphead and Mugman](assets/cover.jpg)

# Cuphead Unlock FPS Ultrawide

**English** | [Português](README.pt-BR.md) | [FPS-only version](../README.md)

The ultrawide edition of Cuphead Unlock FPS. It fills more of 21:9 and 32:9 screens without stretching or cropping the game, and includes everything the [FPS-only version](../README.md) does.

> **Status:** not tested in the running game yet. The installers were tested with the real game file, and the picture was checked in simulated images made with the game's scenery. If something looks wrong, [open an issue](https://github.com/Vevo999/Cuphead-Unlock-FPS/issues) with the stage name and your resolution.

## Which version should I use?

| Your screen | Version |
| --- | --- |
| 16:9 (1920x1080, 2560x1440, 3840x2160) | [FPS-only](../README.md) |
| 21:9 (2560x1080, 3440x1440) or 32:9 (3840x1080, 5120x1440) | This one |

Install only one of them. Both unlock the frame rate, keep the game speed 1:1 and [limit FPS to 5% below your monitor's refresh rate](../README.md#the-fps-limit). On a 16:9 screen this version shows the same picture as the original game.

## How it works

Cuphead was drawn for 16:9, so on a wider screen it leaves black bars at the sides. Stretching the picture would deform the art, and zooming in would cut the top and bottom. This mod keeps the original height and shape, and opens the camera to the sides.

What appears there depends on the stage. The dashed lines mark the original 16:9 picture:

![The three ways the sides are filled: extra scenery, mirror image and fade to black](assets/how-it-works.svg)

1. **Extra scenery.** Many stages have art past the edges of the original picture. The mod shows it and stops the camera where the drawing ends, so you never see an empty border.
2. **Mirror image.** Where the art ends, the mod continues it reflected. Both sides of the join are the same, so there is no visible line. Only the scenery is reflected: bosses, players, shots and health are not duplicated, and they still move over the reflected part.
3. **Fade to black.** In some stages a reflection repeats faces or large objects. There, the sides darken softly to black.

### Stage by stage

| Sides | Where |
| --- | --- |
| Extra scenery, with little or no mirror on 21:9 | The six run and gun stages, the maps of Inkwell Isles 1 to 3 and the DLC, Wally Warbles, Grim Matchstick, Hilda Berg, Ribby and Croaks, Goopy Le Grande, Dr. Kahl's Robot, Beppi, Tipsy Troop, Phear Lap, Mr. Chimes, the mausoleums, the Chalice tutorial and the King of Games' castle |
| Mirror image | Tutorial, The Root Pack, Cagney Carnation, Captain Brineybeard, Rumor Honeybottoms, Werner Werman, Cala Maria, Sally Stageplay, Pip and Dot, Pirouletta, King Dice, The Devil, Esther Winchester, Moonshine Mob, Chef Saltbaker, and the Knight, Pawns, Rook and Bishop |
| Fade to black | Baroness Von Bon Bon, Phantom Express, Chips Bettigan, Mr. Wheezy, Hopus Pocus, Mangosteen, Mortimer Freeze and the Queen |
| Fade to black, because the scenery could not be checked | Djimmi the Great, The Howling Aces, Glumstone the Giant and the graveyard |
| Original 16:9, with black bars | Title, menus, shops, cutscenes, the Inkwell Hell map, Elder Kettle's house, Chef Saltbaker's bakery, King Dice's gate and the plane tutorial |

On 32:9 the extra scenery runs out sooner, so the mirror image covers more of the screen.

### What changes while you play

- **Players:** the invisible walls stay where they were, so you cannot walk or fly into the extra area.
- **Shots and enemies:** more of the stage counts as visible. Your shots fly farther before disappearing, and in run and gun stages some enemies react a little earlier. In three fights where enemies turn back at the edge of the picture, that edge stays in its original place.
- **Waiting enemies:** some wait just outside the original picture for their turn. The mod hides them until they move.
- **Camera:** in a few stages and near the ends of the run and gun stages it follows you a little less, so it does not leave the drawing.
- **Health and cards:** they stay in the corners of the stage picture, before the mirrored or dark part.
- **Things you may notice:** near the join, background objects can appear twice, and moving backgrounds run the opposite way in the mirrored part.

## Install on Windows

You need Cuphead on Windows 10 or 11. There is nothing else to install.

1. Close Cuphead.
2. Download **[CupheadUnlockFPS-Ultrawide.exe](https://github.com/Vevo999/Cuphead-Unlock-FPS/raw/main/ultrawide/download/CupheadUnlockFPS-Ultrawide.exe)**.
3. Open it. It finds the Steam copy of the game by itself. If it does not, click **Change...** and choose the folder that contains `Cuphead.exe`.
4. Click **Install mod** (or **Install again**, if you already use the FPS-only version) and wait for the "Done!" message.
5. Start the game and choose your screen's own resolution in the options, such as 3440x1440.

Windows may show a blue "Windows protected your PC" warning, because the program has no paid digital signature. To continue, click **More info > Run anyway**. The checksum is in [SHA256SUMS.txt](download/SHA256SUMS.txt).

## Install on Linux and Steam Deck

These steps are for the Windows version of the game running through Steam with Proton, on 64-bit (x86-64) systems. They have not been tested with the game running on Proton. The Steam Deck's own screen is 16:10, so there this version only makes sense with an ultrawide monitor connected.

1. Close Cuphead.
2. Open a terminal, paste this command and press Enter:

```bash
curl -fL -o ~/cuphead-unlock-fps-ultrawide https://github.com/Vevo999/Cuphead-Unlock-FPS/raw/main/ultrawide/download/cuphead-unlock-fps-ultrawide-linux && chmod +x ~/cuphead-unlock-fps-ultrawide && ~/cuphead-unlock-fps-ultrawide
```

3. Type `1` and press Enter to install. Then start the game from Steam and choose your screen's resolution in the options.

## Switch versions or uninstall

- **Go back to FPS-only:** open the [FPS-only installer](../README.md#install-on-windows) and click **Install again**. You do not need to remove this version first.
- **Remove the mod:** open the program and click **Remove mod**. On Linux, run `~/cuphead-unlock-fps-ultrawide` and type `2`. The original game file comes back.

## Try it on a 16:9 screen

In Steam, open **Properties > General > Launch Options** for Cuphead and paste:

```text
-screen-fullscreen 0 -screen-width 2560 -screen-height 1080
```

The game opens in a 21:9 window. Afterwards, clear that line and choose your usual resolution in the game options.

## Common questions

- **I still see black bars in a stage.** Check that the game is using your screen's own resolution, then look for the stage in the table above.
- **Can I choose the mirror or the fade myself?** Not in the installer. The choice is made per stage in [`src/Helper/Wide.cs`](../src/Helper/Wide.cs).
- **Does it work on other wide shapes?** Yes. The mod reads the shape of the game window and opens the picture only as far as needed.

For G-SYNC, FreeSync, the FPS limit and other problems, see the [main tutorial](../README.md).

## For developers

Both versions come from the same code. Add `-p:Ultrawide=true` to build this one:

```bash
dotnet build src/Installer -c Release -f net472 -p:Ultrawide=true
dotnet publish src/Installer -c Release -f net8.0 -p:Ultrawide=true
```

`src/Helper/Wide.cs` holds the limits and the choice for each stage. `src/Helper/SideScenery.cs` draws the sides.

## Credits

Cuphead, its characters and its art belong to [Studio MDHR](https://studiomdhr.com). This is an unofficial fan mod, not affiliated with or endorsed by the studio. The cover uses the studio's official art only to identify the game. Support the creators by buying the game. Tools used: [THIRD-PARTY-NOTICES.md](../THIRD-PARTY-NOTICES.md).
