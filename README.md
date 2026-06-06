# Geometry Collection - Unity Technical Test

A top-down collecting game developed for the FXMedia Unity Developer Intern (Android) technical test. Built using Unity 6000.4.0f1 (URP).

## 🚀 Features (Core & Bonus Included)
- **Tap-to-Move Navigation:** Fluid movement using AI NavMesh.
- **Dynamic Obstacle Avoidance:** Player automatically paths around barriers.
- **Scoring System:** 3 different item types yielding different point values (Sphere = 10, Cylinder = 20, Cube = 30).
- **Juicy Feedback:** Particle effects and sound effects trigger upon item collection.
- **Combo Momentum System:** A countdown multiplier that increases score gain but demands faster collection.
- **Randomized Spawner:** Infinite item spawning within designated arena bounds.
- **Game Manager:** 60-second timer, High Score saving (via PlayerPrefs), and complete UI state management (Main Menu, Game Over).

## 🛠️ How to Open the Project
1. Clone or download this repository as a ZIP file.
2. Open **Unity Hub** and click **Add > Add project from disk**.
3. Select the extracted folder.
4. Open the project using **Unity 6000.4.0f1**.
5. Once opened, navigate to the `Assets/Scenes` folder and open `SampleScene`.

## 📱 How to Build the APK
1. In the Unity Editor, go to **File > Build Profiles**.
2. Ensure the target platform is set to **Android**.
3. Ensure `SampleScene` is checked in the "Scenes in Build" list.
4. Click **Build**, choose a destination folder, name the file `GeometryCollection.apk`, and wait for the compilation to finish.

## 🕹️ How to Test & Play
1. **Installation:** Transfer the built `.apk` file to an Android device and install it.
2. **Start:** Tap the "PLAY" button on the Main Menu to begin.
3. **Controls:** Tap anywhere on the ground. The player (blue capsule) will automatically move to the tapped location while avoiding the wall.
4. **Objective:** Move into the primitive objects (Sphere, Cylinder, Cube) to collect them. Keep collecting rapidly to maintain and increase your Combo Multiplier bar before it depletes!
5. **Endgame:** The game ends after 60 seconds. Try to beat your High Score on the next run!