# More Houses & Decor

Formerly Houses and Decorations. It is the same mod under a new name, so your towns and settings stay as they are.

More Houses & Decor is a Timberborn mod with 48 decorations for walls, windows and doors, and five new homes, for each faction in its own style.

[Steam Workshop page](https://steamcommunity.com/sharedfiles/filedetails/?id=3864797175) · [mod.io page](https://mod.io/g/timberborn/m/houses-and-decorations) · [All my Timberborn mods](https://github.com/IsaacMujica/timberborn-mods)

![Folktails houses with awnings, beams and flower boxes](pictures/01-folktails-houses.jpg)

## What it does for players

- Hang beams, flower boxes, shutters, awnings, lanterns, baskets and signs on your walls, on every side and floor.
- Give every design its own toolbar button, or use ten buttons and pick a design from pictures while you place it. Change it later for free.
- Build four new houses that fit beside the game's own and on top of them.
- Later, build a warm home for 16 beavers. Sleeping there fills a new need, Cosy Home, for +2 wellbeing.
- Remove the mod whenever you want: the save still loads.

![Iron Teeth houses](pictures/02-iron-teeth-houses.jpg)

## Requirements

- Timberborn 1.1.2.9 or newer
- [Harmony](https://steamcommunity.com/sharedfiles/filedetails/?id=3284904751) 2.4.1 or newer
- Optional: [Mod Settings](https://steamcommunity.com/sharedfiles/filedetails/?id=3283831040) 1.1.1 or newer, for the two switches
- Optional: [Better Toolbar](https://github.com/IsaacMujica/timberborn-better-toolbar) 0.6.8 or newer, which sorts the buildings with its filters

## The houses

All have a flat roof you can build on. Sizes are width, depth and height.

| House | Faction | Size | Beds | Logs | Science |
|---|---|---|---|---|---|
| Wide Lodge | Folktails | 3x2x1 | 4 | 17 | 0 |
| Corner Lodge | Folktails | 2x2x2 | 4 | 17 | 0 |
| Tall Lodge | Folktails | 2x2x3 | 8 | 34 | 250 |
| Long Lodge | Folktails | 2x4x2 | 11 | 47 | 250 |
| Bunk | Iron Teeth | 1x1x2 | 1 | 5 | 50 |
| Small Barrack | Iron Teeth | 2x2x2 | 6 | 27 | 0 |
| Corner Rowhouse | Iron Teeth | 2x2x3 | 7 | 32 | 180 |
| Tall Barrack | Iron Teeth | 3x2x3 | 14 | 63 | 400 |

## The late homes

| Home | Faction | Size | Beds | Cost | Science | Runs on |
|---|---|---|---|---|---|---|
| Hearth Lodge | Folktails | 3x3x3 | 16 | 60 logs, 40 treated planks, 10 metal blocks | 2,500 | 0.1 log an hour |
| Steam Rowhouse | Iron Teeth | 2x2x5 | 16 | 40 logs, 40 planks, 20 metal blocks | 3,000 | 60 hp |

Haulers bring the logs to the Hearth Lodge, and beavers have kits there. A cold home works like any other, it only doesn't fill Cosy Home.

![The Hearth Lodge between two smaller lodges](pictures/11-hearth-lodge.jpg)

![The Steam Rowhouse beside other Iron Teeth homes](pictures/12-steam-rowhouse.jpg)

## How it works

This describes version 0.3.0.1.

### Designs and buttons
Each design is a building of its own, so saves, copying and removal work as the game does them. Designs of a group cost the same, so changing one uses no goods.

The toolbar can show the designs in two ways:

- **Grouped:** ten buttons, one per group, for the design you used last. You pick another from pictures while you place it. This is the default without Better Toolbar.
- **Every design:** each of the 48 decorations has its own button, and no pictures show while you place it. This is the default with Better Toolbar, which has filters for them.

You can switch in the settings. It counts from the next time you load a town.

![Picking a design while placing, with grouped buttons](pictures/09-toolbar-designs.jpg)

![Changing a finished decoration](pictures/10-change-design.jpg)

### Hanging on a wall
The game only offers tiles on top of the ground or a roof. The mod looks for the wall you point at and puts the decoration in front of it, at that height. A tile counts as a wall when the building fills it, so houses and most work buildings work, and paths, platforms, bridges and fences don't. Different kinds of decoration can share one piece of wall.

The game deletes buildings that nothing holds up when a save loads. The mod tells it which ones hang on a wall. Builders may work on them from up to several levels below.

![Folktails beams and shutters](pictures/03-folktails-beams-shutters.jpg)

![Iron Teeth beams and shutters](pictures/05-iron-teeth-beams-shutters.jpg)

### When the wall goes
The decorations go with it, one frame later, so a wall that is swapped in a single step keeps them.

### Warm homes
Sleeping in a warm home fills Cosy Home by 0.3 an hour, and the need falls by 0.4 a day. It never goes below zero. The Steam Rowhouse warms by its share of the power: with half the power, beavers get about half as much. The window of the home says whether it is warm, and smoke or steam rises while it is.

One component on these two homes looks once per tick if the stove burns or the boiler has power. It changes none of the game's methods. The game gives every building with a stove or a power input a pause button, so these homes have one too. A paused home sends its beavers away.

![The Steam Rowhouse at night](pictures/13-steam-rowhouse-night.jpg)

![The window of a warm Steam Rowhouse](pictures/14-cosy-home-window.jpg)

### Toolbar
The mod has a toolbar group of its own, with five homes and the decorations. With Better Toolbar, the houses stay in Housing and the decorations in Decoration. When the game's bar has more groups than fit on your screen, the mod puts them on more rows.

![Folktails, close up](pictures/07-folktails-close.jpg)

![Iron Teeth, close up](pictures/08-iron-teeth-close.jpg)

## Settings

With Mod Settings installed:

| Setting | At first |
|---|---|
| Take decorations down when their wall is gone | On |
| Group the decorations under ten toolbar buttons | Off with Better Toolbar, on without it |

## Removing the mod

Save once with the mod, then remove it. The save still loads. The Wide, Tall and Long Lodge, the Hearth Lodge, the Tall Barrack and the Steam Rowhouse become houses of the game with fewer beds. The other four houses and the decorations disappear, and their beavers look for a new home. A house with something on its roof becomes platforms, so what it carries stays. Put the mod back before you save again and everything returns. How that works is in [removal/](removal).

## Known limits

- Decorations are only for looks. They don't change wellbeing.
- 150 decorations made no measurable difference to the FPS. That was version 0.2.4.0 in one large city on one PC.
- With a button for every design but without Better Toolbar, the second row of buttons can cover the cost box under the tooltip of the building you chose.
- The house doors are separate parts that another mod can open. Without such a mod they stay shut, and Player.log shows one harmless warning about `PackageAnimationBuildingsSpec`.

## Build it yourself

You need bash (Git Bash works), the .NET SDK, your own copy of Timberborn and the Harmony mod. The game's files are not included here.

```bash
./build.sh "<Timberborn>/Timberborn_Data/Managed" "<folder with 0Harmony.dll>"
```

It writes the mod to `out/`, never to the Mods folder. `mod/` holds the finished models, icons, building files and texts. The models name the game's own materials, and the game draws them. The Blender scripts that made the models are not included.

## Report a problem

Post in the Discussions tab of the [Workshop page](https://steamcommunity.com/sharedfiles/filedetails/?id=3864797175) and attach your full log:

1. Close the game right after the problem happens, because the log is replaced each time the game starts.
2. Press Win+R, paste `%USERPROFILE%\AppData\LocalLow\Mechanistry\Timberborn` and press Enter.
3. Take `Player.log`, or `Player-prev.log` if you already restarted the game.
4. If the game showed an error window, also take the newest zip from `Documents\Timberborn\Error reports`.
5. Upload the files to a file host and paste the link in your post, with what you were doing and your mod list.

## About

- Version described: 0.3.0.1. The version history is in the Workshop page's Change Notes.
- Made with the help of AI: AI tools were used to write, test and document this mod.
- Licence: [MIT](LICENSE). You may reuse and change this code if you keep the copyright notice. It covers this repository only, not the game or other mods.
- This is a fan-made mod. It is not made or endorsed by Mechanistry.
