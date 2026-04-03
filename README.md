# SimGame

A city/traffic simulation game blending **Cities Skylines 2** mechanics with **Age of Empires** combat. Built in Unity 6 with URP.

## Tech Stack

- Unity 6 (6000.3.12f1)
- Universal Render Pipeline (URP) 17.3.0
- C# / MonoBehaviour (DOTS deferred until needed)

## Phase Roadmap

| Phase | Goal | Status |
|---|---|---|
| 1 | C# + Unity basics — car follows waypoint road | In progress |
| 2 | A* pathfinding, grid systems, state machines — 50 cars on grid city | Pending |
| 3 | Zoning, population, disasters, war/combat | Pending |

## Project Structure

```
Assets/_Game/
├── Scripts/
│   ├── Infrastructure/   — road network, waypoints, grid builder
│   ├── Simulation/       — car controller, spawner, traffic manager
│   ├── Shared/           — interfaces, enums
│   ├── UI/               — debug overlay
│   └── Editor/           — scene view gizmo tools
├── Prefabs/
├── Materials/
├── Meshes/
└── Scenes/
```

## Running the Project

1. Open in Unity 6+
2. Open `Assets/_Game/Scenes/Prototype_01_SingleCar`
3. Hit Play
