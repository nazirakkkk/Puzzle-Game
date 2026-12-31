# 🧩 Puzzle Game

A 2D puzzle game for Android made with Unity: drag animals onto their silhouettes and rebuild a picture by rotating its pieces. The game has children's background music provided by the course instructor.

> **📦 Old study project (archive).** This is an old university assignment, uploaded to keep it as part of my coursework history. It is no longer developed or maintained and still has some [known issues](#known-issues).

| | |
| --- | --- |
| **University** | Astana IT University |
| **Course** | Game Development |
| **Assignment** | Assignment 2: Puzzle Game |
| **Engine** | Unity 6 (6000.3.1f1) |
| **Platform** | Android |
| **Author** | [@nazirakkkk](https://github.com/nazirakkkk) |

## About the game

This is an archived coursework project built with Unity for Android as part of the Game Development course at Astana IT University (based on Assignment 2: Puzzle Game). It features a main menu, background music, and two playable levels: dragging animal sprites onto their matching silhouettes, and rotating puzzle pieces to restore a full picture. The repository is kept as-is for reference and still contains a few known quirks, including a non-functional Exit button, `Free Aspect` scaling, and a minor win-condition bug on the second level. All sprites and background music were provided by the course instructor for educational purposes.

### Main menu

- **First level**: opens level 1.
- **Second level**: opens level 2.
- **Exit**: unfinished, does not work yet.

<img width="1228" height="596" alt="Снимок экрана 2026-12-31 204745" src="https://github.com/user-attachments/assets/c3957bfd-c59b-4806-86c3-03e95a5b2a98" />

### Level 1: Animals and silhouettes

Drag each animal onto its matching silhouette. When you win, an animated **"You win!"** message appears.

<img width="1067" height="550" alt="image" src="https://github.com/user-attachments/assets/f54edb7d-9825-483e-aba0-a82ca0e25dc5" />

<img width="1056" height="547" alt="image" src="https://github.com/user-attachments/assets/75166476-f341-4a98-86b6-e09a637a83bd" />

### Level 2: Rotating picture puzzle

Rotate the pieces until the picture is complete. A **"You win!"** message appears (without animation).

<img width="1237" height="547" alt="image" src="https://github.com/user-attachments/assets/066d4a76-fe30-4116-b9e9-1cdd2244a78d" />


<img width="1230" height="552" alt="Снимок экрана 2026-12-31 204846" src="https://github.com/user-attachments/assets/58e78ca1-8208-4d45-a796-8807badbd650" />


## Getting started

### Requirements

- Unity Hub and **Unity 6000.3.1f1**.
- To build for a phone: the **Android Build Support** module (including Android SDK & NDK Tools and OpenJDK).

### Run in the Unity Editor

1. Clone the repository:

   ```bash
   git clone https://github.com/nazirakkkk/Puzzle-Game.git
   ```

2. In Unity Hub, click **Add → Add project from disk** and select the `Puzzle-Game` folder.
3. Open the project. The first launch may take a few minutes while Unity recreates the `Library/` folder.
4. In the **Project** window, find the main menu scene in `Assets/`, open it and press **Play**.

### Build for Android

1. Open **File → Build Profiles**, select **Android** and switch the platform.
2. Make sure the menu and both levels are in the scene list, with the menu first.
3. Click **Build** to get an APK, or **Build And Run** with a phone connected and USB debugging enabled.

## Known issues

| Issue | Details |
| --- | --- |
| **Exit** button does not work | The feature was not finished. Close the game using your phone's controls. |
| UI elements may be misaligned | The project uses **Free Aspect**, so the layout can differ on screens with other aspect ratios. |
| No win animation on level 2 | The "You win!" message simply appears. |
| Unity Remote error in the Editor | This comes from an Editor setting. See the fix below. |

### `CommandInvokationFailure: Unity Remote requirements check failed`

This message (mentioning `adb forward tcp:7201`) appears when a Unity Remote device is selected in the Editor settings but no phone is connected. It is not a bug in the game itself.

**Fix:** go to **Edit → Project Settings → Editor → Unity Remote** and set **Device** to **None**. The game then runs on a computer without a phone.

## Project structure

```text
Assets/            game scenes and assets
ProjectSettings/   project settings
```


## Credits and assets

- **Background music:** children's music provided by the course instructor.
- **Animal and background sprites:** provided by the course instructor.
- I did not create these materials. They are used here for educational purposes only, and all rights belong to their original authors. Please do not reuse them without permission.
- The game itself was put together by me as a Game Development coursework assignment.
