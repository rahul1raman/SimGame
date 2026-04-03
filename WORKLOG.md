# Work Log

Progress notes for the SimGame project. Most recent entry at the top.

---

## 2026-04-03

### Camera Controller (`feature/camera-controller`)
- Implemented CS2-style pivot camera (`CameraController.cs`)
- Controls: WASD pan, Q/E orbit, right-mouse tilt, scroll zoom, T resets tilt
- Uses pivot-point architecture — camera orbits a ground-level focus point
  so panning is preserved across zoom and rotation
- Fixed pink material issue on imported SimplePoly City assets
  (Window → Rendering → Render Pipeline Converter, Built-in → URP)
- **Known issue:** zoom momentum/acceleration needs work — see TODO in `HandleZoom()`

### Phase 1 Prototype (`main`)
- Waypoint-based road network: `WaypointNode`, `WaypointPath`, `RoadNetwork`
- Car agent following waypoints: `CarController` implementing `IAgent`
- Car spawner with coroutine stagger: `CarSpawner`
- Singleton traffic registry: `TrafficManager`
- Debug HUD (FPS + car count, toggle with F1): `DebugOverlay`
- Procedural grid builder stub: `CityGridBuilder`
- Scene view gizmo tools: `WaypointPathEditor`
- Prototype_01_SingleCar scene: working car on waypoint loop with 3D model
- Fixed car floating off ground on waypoint Y drag (flatten target to XZ plane)

---

## Roadmap Reminder
- **Phase 1** (current): C# + Unity basics → car follows road ✅
- **Phase 2**: A* pathfinding, grid systems, state machines → 50 cars on grid city
- **Phase 3**: Zoning, population, disasters, war/combat
