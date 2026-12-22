# Fear of the Dark

**Solo project · Second semester · Unity 6 · C# · Universal Render Pipeline · About 4 months**

Inside the mansion, you're the seeker. Find the puppet before the lights go out. Once you reach the forest, the roles reverse. The Sinner hunts you while you search for six artefacts to open the gate.

[**Full walkthrough · spoilers**](WALKTHROUGH.md) · [**Gameplay · 45 s**](media/Fear-Gameplay.mp4?raw=true) · [**Terrain breakdown · 18 s**](media/Fear-Terrain.mp4?raw=true) · [**Music credits**](CREDITS.md)

[![Explore the mansion in Fear of the Dark](media/preview.gif)](media/Fear-Gameplay.mp4?raw=true)

> Contains flashing lights, sudden sounds and horror imagery.

The gameplay montage uses scripted camera movements in a separate capture build. I mixed the sound effects from the project and left the commercial music out of the video.

## A game of hide-and-seek

I gave the [puppet](Assets/Scripts/Puppet.cs) nine hiding places. Each time you find it, [the clock restarts](Assets/Scripts/PuppetPhases.cs). The hardest decision is when to stop working on a puzzle and start listening for it.

| Phase duration | What changes |
| --- | --- |
| 60 seconds | The lights stay on. You have to find the silent puppet by sight. |
| 33 seconds | The lights flicker and six radios start playing. Listen for the puppet through the music and static. |
| 18 seconds | The lights and radios go out. The puppet is the only sound left to guide you. |

| The mansion | The puppet |
| --- | --- |
| [![Inside the mansion](media/hall.jpg)](media/hall.jpg) | [![The puppet](media/puppet.jpg)](media/puppet.jpg) |

| The approach | The Sinner |
| --- | --- |
| [![The mansion under a red sky](media/estate.jpg)](media/estate.jpg) | [![The Sinner in the forest](media/sinner.jpg)](media/sinner.jpg) |

In the forest, the [Sinner's state machine](Assets/Scripts/Sinner%20Scripts/FSM.cs) switches between idle, investigation, pursuit and stun. A well-timed [flash](Assets/Scripts/Sinner%20Scripts/FlashDetection.cs) interrupts a chase. The cooldown gives you a reason to save it until you need it.

## How I built the environment

### Terrain generation and multithreading

[![Terrain generated with four worker threads](media/terrain.jpg)](media/Fear-Terrain.mp4?raw=true)

I wrote a [single-threaded generator](Assets/Scripts/MeshGeneration/MeshGenerator.cs) and a [multithreaded version](Assets/Scripts/MultiThreading/MultithreadedMeshgenerator.cs). Both mix low-frequency hills with higher-frequency detail at a 70/30 ratio.

The threaded version splits the grid along the Z axis. Each worker writes to a separate range of rows. The caller waits for the workers to finish before applying the height curve and building the Unity mesh. Smaller grids take the single-threaded path.

With the same seed, one, four and eight workers produced the same 63,001 vertices.

The [18-second breakdown](media/Fear-Terrain.mp4?raw=true) visualises an exported mesh. Each colour marks the rows assigned to one worker.

<details>
<summary>Reproduce the mesh test in Unity</summary>

In a Unity 6 scene, add [MultithreadedMeshgenerator](Assets/Scripts/MultiThreading/MultithreadedMeshgenerator.cs) to an empty GameObject and assign a material. Set Noise Scale to 0.85, Height Multiplier to 14, Persistence to 0.52, Lacunarity to 2 and Steps to 280. Set Grid Size to 250, Octaves to 9 and Cell Size to 1. Keep the seed fixed and change Thread Count between 1, 4 and 8. Choose **Generate Mesh** from the component menu and compare the Console output.

</details>

### Designer Tool

[![Painting a forest with the prefab brush in the Unity editor](media/brush.png)](media/brush.png)

Placing every tree individually made it hard to iterate on the forest. I built a prefab brush under **Tools → Designer Tool**. It samples positions within the brush, casts rays onto the terrain and can align each object to the surface normal. Placements support Undo.

[Brush logic](Assets/Editor/DesignerController.cs) · [Settings](Assets/Editor/DesignerModel.cs) · [Editor window](Assets/Editor/DesignerView.cs)

### Shaders and visual effects

| [Pentagram](Assets/Shader/Pentagram_Shader.shadergraph) | [Puppet eye](Assets/Shader/Puppet_Eye.shadergraph) | [Night sky](Assets/Shader/Night_Sky.shadergraph) |
| --- | --- | --- |
| ![Glowing pentagram](media/sigil.png) | ![The puppet's eyes](media/eyes.png) | ![Red sky above the trees](media/sky.png) |

The editor and effect images above come from my original game design document.

## Controls

The settings and pause menus include a controls guide. [Settings](media/settings.jpg) · [Pause menu controls](media/controls.jpg) · [Startup warning](media/warning.jpg)

| Action | Keyboard and mouse | Controller |
| --- | --- | --- |
| Move / look | WASD / mouse | Left / right stick |
| Interact | E | RT / R2 |
| Sprint | Left Shift | LB / L1 |
| Crouch | Ctrl | B / Circle |
| Flash | F | LT / L2 |
| Pause | Esc | Menu / Options |

This portfolio contains my [scripts](Assets/Scripts), [editor tools](Assets/Editor), shader graphs and gameplay footage. The complete Unity project and Windows build stay private because they include third-party assets and recordings.

I built the gameplay, editor tools and procedural systems. The project includes third-party art and audio. See [credits and attribution status](CREDITS.md).
