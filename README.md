# Unity Gameplay Systems Toolkit

A modular collection of reusable gameplay systems for Unity, with a fully playable third-person demo scene.

![Gameplay](Gameplay.gif)

![Screenshot](Screenshot.png)

**Developer:** Hamid Yousefi  
**Website:** [hamidcodes.com](https://hamidcodes.com)

## Features

- **Health System** - HP tracking, damage, healing, and death events
- **Inventory System** - Item collection with pickup, add/remove, and has-item checks
- **Object Pooling** - Enemy recycling with zero runtime allocations
- **Save System** - JSON-based save/load with persistent score and level data
- **Playable Demo** - Third-person scene wiring all four systems together

## Systems Overview

### HealthSystem
Tracks current and max HP. Fires events on damage, heal, and death. Used by both player and enemies.

### InventorySystem
Manages a list of `Item` ScriptableObjects. Supports add, remove, and has-item queries with C# events.

### ObjectPool
Pre-instantiates a pool of GameObjects at startup. Reuses them instead of Instantiate/Destroy at runtime.

### SaveManager
Serializes `GameData` to JSON and writes to `Application.persistentDataPath`. Supports save, load, and delete.

## Demo Scene Controls

| Key | Action |
|---|---|
| `WASD` | Move player |
| `Space` | Jump (double jump supported) |
| `Left Click` | Attack (requires Sword item in inventory) |
| `H` | Heal 20 HP |
| `L` | Load saved game |
| `P` | Toggle cursor lock |
| `R` | Restart scene |

## Project Structure

```
Assets/
├── Scenes/
│   ├── MainMenu.unity
│   └── GameScene.unity
├── Scripts/
│   ├── Systems/
│   │   ├── Health/       → HealthSystem.cs, DamageDealer.cs
│   │   ├── Inventory/    → InventorySystem.cs, Item.cs, ItemPickup.cs
│   │   ├── Pooling/      → ObjectPool.cs, PooledObject.cs
│   │   └── Save/         → SaveManager.cs, GameData.cs
│   ├── Demo/             → PlayerController.cs, EnemyAI.cs, EnemySpawner.cs,
│   │                        GameDemo.cs, CameraFollow.cs, WeaponHolder.cs,
│   │                        MainMenu.cs, PauseMenu.cs, ItemSpawner.cs,
│   │                        PickupRespawner.cs, SceneSetup.cs
│   └── GameUI.cs
├── Prefab/
│   └── Enemy.prefab
└── Sword.asset
```

## Setup Instructions

1. Open the project in Unity (2021.3 or later recommended)
2. Open `Assets/Scenes/GameScene.unity`
3. The scene is built procedurally at runtime via `SceneSetup` (ground, walls, and obstacles are auto-generated)
4. Make sure the following GameObjects are in the scene:
   - **Player** — with `PlayerController`, `HealthSystem`, `InventorySystem`, `Rigidbody`
   - **Camera** — with `CameraFollow`, target set to Player
   - **GameManager** — with `GameDemo`, `SaveManager`, `EnemySpawner`, `ObjectPool`
   - **Canvas** — with `GameUI`, `PauseMenu`
   - **SceneSetup** — any GameObject to procedurally build the environment
5. Assign all Inspector references for each script
6. Drag `Sword.asset` into `PlayerController → Sword Item` field
7. Drag `InventorySystem` (from Player) into `PlayerController → Inventory System` field
8. Press Play

## Requirements

- Unity 2021.3 or newer
- TextMeshPro (included via Package Manager)

## Known Issues

- None currently reported

## Credits

**Created by:** Hamid Yousefi  
**Website:** [hamidcodes.com](https://hamidcodes.com)  
**GitHub:** [github.com/TheHamidCodes](https://github.com/TheHamidCodes)

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## Connect

- 🌐 Website: [hamidcodes.com](https://hamidcodes.com)
- 💼 LinkedIn: [linkedin.com/in/thehamidcodes](https://linkedin.com/in/thehamidcodes)
- 🐙 GitHub: [github.com/TheHamidCodes](https://github.com/TheHamidCodes)
- 📧 Email: hamidyousefi1992@gmail.com

## Support

If you find this project helpful, please give it a ⭐ on GitHub!

---

**Made with ❤️ by [Hamid Yousefi](https://hamidcodes.com)**
