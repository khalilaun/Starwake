# Starwake
**A 120-level space runner** · Unity 6 · C# · Khalil Aun

**[Download for Mac](https://github.com/khalilaun/Starwake/releases/download/v1.0.0/Starwake-Mac.zip)** · Unzip and open the app. Unity is not required.

Run around the inside of a tunnel. A wall becomes your floor as you steer through a corner, and a jump carries you over missing panels.

<a href="./Gameplay.png?raw=true"><img src="./Gameplay.png" alt="Starwake gameplay" width="720"></a>

[Open full-resolution gameplay screenshot](./Gameplay.png?raw=true)

## How to play

Choose **Fast** or **Hard**, then start your journey. The level menu tracks unlocked stages. Customize Nova from the main menu.

| Control | Action |
| --- | --- |
| A / D or ← / → | Steer along the floor, walls and ceiling |
| Space or ↑ | Jump |
| R | Restart the level |
| P or Esc | Pause |

## How it works

I turn the runner’s position around the tunnel into a camera angle. The camera starts rolling before Nova reaches a corner, so the next wall comes into view before the landing.

[Read the implementation in Flight.cs](Flight.cs)

## Run the project

1. [Download the Unity project](Starwake.zip) and extract it.
2. In Unity Hub, select **Add project from disk** and choose the extracted folder containing `Assets`, `Packages` and `ProjectSettings`.
3. Open with Unity **6000.3.26f1** and let the packages import.
4. Open `Assets/Starwake.unity` and press **Play**.

The C# files above are included for quick review. The ZIP contains the full project with its scene, scripts, assets and settings.

## Screenshots

<a href="./Menu.png?raw=true"><img src="./Menu.png" alt="Starwake menu" width="720"></a>

<a href="./Customization.png?raw=true"><img src="./Customization.png" alt="Customization options" width="720"></a>
