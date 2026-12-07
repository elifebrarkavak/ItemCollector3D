# Item Collector 3D

<p align="center">
  <img src="Documentation/Media/cover-poster.png" alt="Item Collector 3D promotional cover showing Barnaby and Ruby on a treasure hunt" width="540">
</p>

**Explore, detect, dig, and grow your treasury.**

Item Collector 3D is a single-player, third-person treasure hunt for Android and iOS. Choose **Barnaby** or **Ruby**, follow the pulses of your detector, and uncover hand-placed treasures across a forest mine, a sandstone canyon, and a crystal-filled underground complex. Each discovery adds to your gold total and brings the next area closer.

[Gameplay](#gameplay) · [Playable areas](#playable-areas) · [Treasure and progression](#treasure-and-progression) · [Run the project](#run-the-project) · [Promotional artwork](#promotional-artwork)

## Gameplay

1. **Explore.** Search trails, mine tunnels, railway crossings, and underground chambers. Green Mine opens with a short tutorial that introduces movement, the detector, and your first dig.
2. **Follow the signal.** The detector beeps faster and its meter rises as you approach hidden treasure. Move around the area to work out where the signal is strongest.
3. **Dig and collect.** Tap **DIG** when you are close enough. Once the treasure is revealed, use **COLLECT** to add it to your total.
4. **Unlock and revisit.** Your gold and discoveries are saved locally. As new areas open, you can return to earlier ones for treasures you missed.

![Unity Game View showing a revealed treasure and the COLLECT action](Documentation/Media/treasure-reveal.png)

## Playable areas

| Area | Environment | Opens at | Hidden treasures | Available gold |
| --- | --- | ---: | ---: | ---: |
| **Green Mine** | A woodland camp, a waterfall, and a lantern-lit mine. Its compact routes teach the detector and digging loop. | Start | 15 | 625 |
| **Rocky Canyon** | A desert outpost with a dry riverbed, railway, and gorge. Broader routes make landmarks more important. | 500 gold | 20 | 840 |
| **Ancient Mine** | A stone gate leads to pillar halls, crystal caverns, and a royal vault across several elevations. | 1,200 gold | 25 | 1,240 |

*Unity Game View captures from all three areas.*

| Green Mine | Rocky Canyon | Ancient Mine |
| --- | --- | --- |
| ![Forest and mine entrance in Green Mine](Documentation/Media/green-mine.png) | ![Sandstone terrain and railway in Rocky Canyon](Documentation/Media/rocky-canyon.png) | ![Underground ruins and crystal lighting in Ancient Mine](Documentation/Media/ancient-mine.png) |

## Treasure and progression

| Rarity | Treasure | Gold |
| --- | --- | ---: |
| Common | Gold Coin | 10 |
| Uncommon | Gold Nugget | 25 |
| Rare | Gold Bar | 50 |
| Epic | Ancient Artifact | 100 |

The three areas contain **60 treasures worth 2,705 gold** in total. Each treasure can be collected once. Higher rarities produce more pronounced visual and audio feedback.

- **Level Complete** appears when you recover every treasure in Green Mine or Rocky Canyon. The next area can open earlier if you reach its gold threshold.
- **Game Complete** is awarded at **2,500 gold**.
- **100% Collection Complete** is a separate achievement for finding **all 60 treasures**.

## Controls

| Action | Mobile | Unity Editor |
| --- | --- | --- |
| Move | Left on-screen joystick | WASD or arrow keys |
| Orbit the camera | Drag on the right side of the screen | Hold the right mouse button and drag |
| Dig or collect | Tap the action button when it appears | Click the action button when it appears |
| Pause | Tap the upper-left Pause button | Esc or the Pause button |

## Run the project

1. Install **Unity 6000.6.9f1** in Unity Hub and open the root of this repository.
2. Let Unity import the project and restore its packages.
3. Open [`MainMenu.unity`](Assets/Scenes/MainMenu.unity) and press **Play**.

### Android

1. Add **Android Build Support**, **Android SDK & NDK Tools**, and **OpenJDK** to the Unity installation.
2. Open **File → Build Profiles** and activate [`Android-Final`](Assets/Settings/Build%20Profiles/Android-Final.asset).
3. Build an APK to a local output directory such as `Builds/`, then install it on an ARM64 device running **Android 8.0 (API 26)** or later.

The Android application ID is `com.finalgame.itemcollector3d`.

### iOS

1. On macOS, install **iOS Build Support** for the same Unity version and install Xcode.
2. Activate the [`iOS`](Assets/Settings/Build%20Profiles/iOS.asset) profile and export an Xcode project.
3. Open the export in Xcode, select a signing team, and run on a connected device with **iOS 17.0** or later.

## Technical overview

- The project uses **C#**, **Universal Render Pipeline 17.6.0**, and **Unity Input System 1.20.1**. The mobile interface is laid out in landscape and accounts for device safe areas.
- The [treasure system](Assets/Scripts/Treasure) handles detection, digging, reveal, and collection. Gold, treasure identifiers, and completion state are handled by the [progression system](Assets/Scripts/Progress).
- Game progress is saved to a local file. Detector tones, digging and collection cues, menu music, and area ambience are generated at runtime.

## Promotional artwork

<p align="center">
  <img src="Documentation/Media/overview-poster.png" alt="Item Collector 3D overview poster showing the three areas, both miners, and the game's treasure totals" width="540">
</p>

The two posters present the game’s settings, characters, and progression. The gameplay images above were captured in Unity Game View.

## Team

**FinalGame · G09** developed the project for **YAM415 Game Programming** at İstanbul Sabahattin Zaim University.

Beyza Karadağ, Elif Ebrar Kavak, Sibel Yetek, and Yunus Emre Aydın.

Font license notices are included for [Bangers](Assets/UI/Fonts/Bangers%20-%20OFL.txt) and [Liberation Sans](Assets/TextMesh%20Pro/Fonts/LiberationSans%20-%20OFL.txt).
