![Cuphead Unlock FPS Ultrawide: the mod title beside Cuphead and Mugman](assets/cover.jpg)

# Cuphead Unlock FPS Ultrawide

**English** | [Português](README.pt-BR.md) | [FPS-only version](../README.md)

The ultrawide edition of Cuphead Unlock FPS. It fills the sides of 21:9 and 32:9 screens in every stage and story scene, without stretching or cropping the game, and includes everything the [FPS-only version](../README.md) does.

> **Status (version 1.11.0):** not confirmed in the running game yet. An earlier version was seen working at 21:9, in the fight with Djimmi the Great. The installation was tested with the real game file, and the picture was checked in simulated images made with the game's scenery, mostly at 3440x1440. If something looks wrong, [open an issue](https://github.com/Vevo999/Cuphead-Unlock-FPS/issues) with the stage name and your resolution.

## Which version should I use?

| Your screen | Version |
| --- | --- |
| 16:9 (1920x1080, 2560x1440, 3840x2160) | [FPS-only](../README.md) |
| 21:9 (2560x1080, 3440x1440) or 32:9 (3840x1080, 5120x1440) | This one |

Install only one of them. Both unlock the frame rate, keep the game speed 1:1 and [limit FPS to 5% below your monitor's refresh rate](../README.md#the-fps-limit). On a 16:9 screen this version shows the same picture as the original game.

## How it works

Cuphead was drawn for 16:9, so on a wider screen it leaves black bars at the sides. Stretching the picture would deform the art, and zooming in would cut the top and bottom. This mod keeps the original height and shape, and opens the camera to the sides.

Each drawing of a stage, such as the sky, the trees or the floor, is continued on its own. The dashed lines mark the original 16:9 picture:

![The three ways the sides are filled: extra scenery, the same drawing going on and mirror image](assets/how-it-works.svg)

1. **Extra scenery.** Many drawings go past the edges of the original picture. The mod shows that part first.
2. **The same drawing goes on.** Where the art ends, another part of the same drawing continues it, not mirrored, over a soft winding seam. Scrolling backgrounds get more real pieces and keep moving in the right direction.
3. **Mirror image.** Where no good seam was found, that drawing continues reflected. Both sides of the join are the same, so there is no visible line. In animated backgrounds, such as Djimmi's desert, the reflection follows every frame and gradually blends into another part of the drawing.

Things that frame the picture, such as the flowers in front or a table cut by the edge, move out to the new edge instead of being repeated.

Players, shots and health are never duplicated. Bosses that the original picture cuts at the edge, such as the Baroness's castle, continue with something from their own body instead of ending in a black hole.

### Stage by stage

| Sides | Where |
| --- | --- |
| Extra scenery and drawings that go on, with a mirror image only in some parts | All boss stages, the mausoleums, the tutorials on foot and the King of Games' castle, except the ones in the next row |
| Mostly mirror image, because the room is symmetrical | Sally Stageplay, the Knight, the Pawns and the Bishop |
| The game's own extra scenery, then a mirror image if it ends | The six run and gun stages |
| The game's own extra scenery | The maps of Inkwell Isles 1 to 3 and the DLC |
| Filled sides, with the original black bars above and below where the scene has them | Story scenes: the opening and ending book, King Dice, the Devil, Elder Kettle, the vault, the DLC scenes and the credits |
| Original 16:9, with a soft dark border | Title, menus, shops, the Inkwell Hell map, Elder Kettle's house, Chef Saltbaker's bakery, King Dice's gate and the plane tutorial |

On 32:9 the extra scenery runs out sooner, so more of the screen is filled by the other two ways, and story scenes keep dark bars at the sides. That shape was checked much less than 21:9.

### What changes while you play

The wider picture should not make the game easier:

- **Invisible walls:** they open up to the edge of the picture only where the boss can reach you there. In all other stages they stay where they were.
  - Both sides: Wally Warbles, Hilda Berg, Cala Maria, Esther Winchester, Djimmi the Great, Dr. Kahl's Robot, Phear Lap, Goopy Le Grande, Chips Bettigan and Mangosteen.
  - Left side only: Captain Brineybeard and Baroness Von Bon Bon.
- **Behind the boss:** in the plane fights of that list, staying behind the boss is not safe. It shoots back with one of its own shots.
- **Boss attacks:** the ones that used to appear, turn around or disappear at the old edge now do it past the wide picture, out of sight. Some that wait off screen come back sooner, to make up for the longer way.
- **Your shots:** they fly farther before disappearing. Homing shots only aim at enemies inside the original picture.
- **Enemies:** in run and gun stages some react a little earlier. In the fights with the Moonshine Mob, Glumstone the Giant and The Howling Aces, some enemies still turn back at the original edge.
- **Things you may notice:** background objects can appear twice, and in some places the mirror image is still visible.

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
- **I already have an older ultrawide version.** Download the new installer and click **Install again**.
- **Does it work on other wide shapes?** Yes. The mod reads the shape of the game window and opens the picture only as far as needed.

For G-SYNC, FreeSync, the FPS limit and other problems, see the [main tutorial](../README.md).

## For developers

Both versions come from the same code. Add `-p:Ultrawide=true` to build this one:

```bash
dotnet build src/Installer -c Release -f net472 -p:Ultrawide=true
dotnet publish src/Installer -c Release -f net8.0 -p:Ultrawide=true
```

In `src/Helper`: `Wide.cs` opens the camera, `Layers.cs` and `LayerTable.cs` continue each drawing, `Aside.cs` moves the ones that frame the picture, `Bodies.cs` continues the bosses, `Walls.cs`, `Behind.cs` and `Edges.cs` keep the fights balanced, `Cutscenes.cs` fills the story scenes and `SideScenery.cs` the run and gun stages.

## Credits

Cuphead, its characters and its art belong to [Studio MDHR](https://studiomdhr.com). This is an unofficial fan mod, not affiliated with or endorsed by the studio. The cover uses the studio's official art only to identify the game. Support the creators by buying the game. Tools used: [THIRD-PARTY-NOTICES.md](../THIRD-PARTY-NOTICES.md).
