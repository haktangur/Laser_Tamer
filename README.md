# Laser Tamer

A 3D **laser reflection puzzle** made in Unity 6. Rotate the mirrors with the mouse to bounce a laser beam around the level until it hits the target.

![Gameplay](Docs/gameplay.gif)

| | |
|---|---|
| **Engine** | Unity 6 (`6000.4.0f1`), URP |
| **Language** | C# |
| **Input** | Unity Input System |
| **Levels** | `SampleScene` (Level 1), `Level2` |

---

## Core Mechanics

### 1. Reflecting laser (iterative raycasting)
![Laser reflection](Docs/laser.png)

`LaserSystem3D.cs` rebuilds the beam every frame:

1. A `Physics.Raycast` is fired from the emitter along its forward direction, filtered by a `LayerMask`.
2. If it hits an object on the **Mirror** layer, the new direction is calculated with `Vector3.Reflect(direction, hit.normal)`. The next ray starts slightly in front of the hit point so it does not collide with the same surface again.
3. This repeats up to `maxReflections` (5) times, with a maximum range of 50 units per segment.
4. Every hit point is collected in a list and passed to a `LineRenderer`, which draws the full bounced beam.

Hitting anything that is not a mirror stops the beam. Missing everything draws the beam out to its maximum range.

### 2. Mouse-driven mirror rotation
![Mirror rotation](Docs/mirrors.png)

`MirrorController.cs` uses the new Input System:

- On click, a ray is cast from the camera through the cursor (`ScreenPointToRay`). Dragging only starts if that ray hits *this* mirror.
- While the button is held, the horizontal mouse delta rotates the mirror around its Y axis. The `rotationSpeed` is set per mirror, so some mirrors turn faster than others.

### 3. Win condition and level flow
- When the beam reaches an object on the **Target** layer, `LaserSystem3D` notifies the `GameManager`.
- `GameManager` (a singleton) shows the win panel exactly once and loads the next scene by build index. After the last level it returns to the first one.
- Level 2 adds more mirrors for a longer reflection path.

---

## Project Structure

```
Assets/
├── LaserSystem3D.cs     Raycast + reflection + LineRenderer
├── MirrorController.cs  Click-and-drag mirror rotation
├── GameManager.cs       Win panel and level progression
└── Scenes/              SampleScene (Level 1), Level2
```

## How to Run

1. Clone the repository and open the folder with **Unity 6000.4.0f1** (or a newer Unity 6 version) through Unity Hub.
2. Open `Assets/Scenes/SampleScene.unity` and press **Play**.

**Controls:** left-click and drag a mirror horizontally to rotate it.

---

## About This Project

All of the gameplay code in this repository was **written by me by hand**. No AI code-generation tools were used to write it. I learned the techniques from **GameDev.tv** courses, the Unity documentation (Physics.Raycast, Vector3.Reflect, LineRenderer, Input System) and tutorial videos.

## Credits

- LiberationSans font (TextMesh Pro): SIL Open Font License
