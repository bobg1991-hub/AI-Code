# AI-Code

Prototype scripts for a roguelite chess concept built for Unity. The player controls two chess-inspired pieces, explores a procedurally generated dungeon grid, and fights enemies using health and abilities instead of classic captures.

## Structure

- `Assets/Scripts/Core` – shared gameplay primitives: stats, movement profiles, abilities, and the `ChessPiece` component.
- `Assets/Scripts/Map` – simple grid-based map generator and tile definitions.
- `Assets/Scripts/Game` – `DungeonRunManager` that wires the map, spawns player pieces, and creates enemy encounters.

## Quick start (Unity)

1. Create/ open a Unity project and drop the `Assets` folder from this repo into it.
2. Add a GameObject with the `MapGenerator` and `DungeonRunManager` components.
3. Assign two player `ChessPiece` prefabs (with `AttackAbility` in their Abilities list) and at least one enemy prefab to the manager.
4. Press Play to iterate on movement rules, procedural layout parameters, and combat tuning.
