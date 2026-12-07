# Item Collector 3D

Item Collector 3D is a third-person treasure hunt for Android and iOS, developed in Unity for YAM415 Game Programming by Team G09 (FinalGame). Play as Barnaby or Ruby and use the detector to find, dig up, and collect treasure in Green Mine, Rocky Canyon, and Ancient Mine.

Earn 2,500 gold to reach **Game Complete**. Collect all 60 treasures to earn **100% Collection Complete**.

## Run in Unity

1. Install **Unity 6000.6.9f1** in Unity Hub and open the root of this repository.
2. Let Unity import the project and restore its packages.
3. Open [`MainMenu.unity`](Assets/Scenes/MainMenu.unity) and press **Play**.

In the Editor, move with WASD or the arrow keys, orbit the camera with the right mouse button, and press Esc to pause. On a phone, use the on-screen joystick, swipe on the right to orbit the camera, and tap **DIG** or **COLLECT** when prompted.

## Build for Android

1. Add **Android Build Support**, **Android SDK & NDK Tools**, and **OpenJDK** to the Unity installation.
2. Open **File → Build Profiles** and activate [`Android-Final`](Assets/Settings/Build%20Profiles/Android-Final.asset).
3. Build an APK to a local output directory such as `Builds/`, then install it on an ARM64 device running Android 8.0 (API 26) or later. The Android application ID is `com.finalgame.itemcollector3d`.

## Build for iOS

1. On macOS, install **iOS Build Support** for the same Unity version and install Xcode.
2. Activate the [`iOS`](Assets/Settings/Build%20Profiles/iOS.asset) profile and export an Xcode project.
3. Open the export in Xcode, select a signing team, and run on a connected device with iOS 17.0 or later.

## Team

Beyza Karadağ, Elif Ebrar Kavak, Sibel Yetek, and Yunus Emre Aydın.
