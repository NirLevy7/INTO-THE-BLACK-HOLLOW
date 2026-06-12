# INTO THE BLACK HOLLOW

A 3D first-person adventure game combining action and puzzle elements, built with Unity 6.

## Gameplay

- **3 difficulty levels** — each unlocks unique paths, challenges, and enemy behavior
- **Weapon-based combat** — shooting mechanics with muzzle flash and blood decal effects
- **Puzzle elements** — environmental challenges that gate progression
- **Dynamic scene transitions** — levels change based on player progress
- **Immersive audio & visuals** — custom skybox, sound effects, and particle systems

## Demo Videos

Watch each difficulty level in action:

| Easy | Medium | Hard |
|------|--------|------|
| [![Easy Level](https://img.youtube.com/vi/TzK6FLSvh6A/0.jpg)](https://youtu.be/TzK6FLSvh6A) | [![Medium Level](https://img.youtube.com/vi/c-cwYNP5CH0/0.jpg)](https://youtu.be/c-cwYNP5CH0) | [![Hard Level](https://img.youtube.com/vi/hexaGvUA6gQ/0.jpg)](https://youtu.be/hexaGvUA6gQ) |

> Start with Easy — it shows the majority of gameplay mechanics.

## Tech Stack

- **Engine:** Unity 6 (6000.0.42f1)
- **Language:** C#
- **Input System:** Unity Input System package
- **Rendering:** Universal Render Pipeline (URP)

## Scenes

| Scene | Description |
|-------|-------------|
| `MainMenu` | Main menu and difficulty selection |
| `SampleScene` | Tutorial / Easy level |
| `CaveScene` | Cave environment level |
| `Spring` | Spring environment level |

## How to Run

1. Clone this repo
2. Open in **Unity 6** (6000.0.42f1 or newer)
3. Open `Assets/Scenes/MainMenu.unity`
4. Press Play

> **Note:** Large third-party asset files (skybox cubemaps, some NPC animations) are excluded from this repo due to Asset Store license restrictions. The game runs without them but the skybox will appear as the default Unity skybox.

## Project Structure

```
Assets/
├── Scenes/          # All game scenes
├── NPC/             # Enemy characters and AI
├── Mine/            # Level-specific assets
├── Sounds/          # Audio clips
├── Materials/       # Custom materials
├── Settings/        # URP render pipeline settings
└── Resources/       # Runtime-loaded assets
```
