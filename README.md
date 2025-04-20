# 🎮 Role-Playing Game 

[![Unity Version](https://img.shields.io/badge/Unity-2022.3%2B-blue.svg)](https://unity.com/)
[![License](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)
[![PRs Welcome](https://img.shields.io/badge/PRs-welcome-brightgreen.svg)](CONTRIBUTING.md)

> An epic 2D action RPG built with Unity featuring dynamic boss battles, magical items, and stunning environmental effects! ⚔️

![Gameplay Preview](Assets/Graphics/preview.gif)

## ✨ Features

### ⚔️ Player Combat System
#### Core Combat Abilities
- 🗡️ **Primary Attack**: Basic sword combat
- 🛡️ **Counter Attack**: Defensive combat maneuvers
- 🎯 **Sword Throw**: Projectile weapon mechanics
- ⚡ **Black Hole**: Special area control ability
- 🔄 **Sword Catch**: Dynamic weapon recovery system

#### Movement Abilities
- 💨 **Dash**: Quick evasive maneuvers
- 🦘 **Wall Jump**: Vertical traversal
- 🏃 **Wall Slide**: Strategic positioning
- 🌟 **Air Control**: Mid-air maneuverability
- 🏃‍♂️ **Ground Movement**: Precise character control

#### State System
Advanced state machine managing:
- 🎮 Combat states
- 🏃‍♂️ Movement states
- 🌟 Special ability states
- 💫 Animation transitions

### 👿 Enemy System
#### Bringer of Death Boss
A formidable boss with complex AI and multiple battle states:
- 🗡️ **Attack State**: Executes melee combat sequences
- 🌟 **Spell Cast State**: Unleashes powerful magical attacks
- ⚡ **Teleport State**: Strategic positioning and surprise attacks
- ⚔️ **Battle State**: Manages overall combat flow and strategy
- 💀 **Death State**: Handles defeat sequence and rewards
- 🧘 **Idle State**: Recovery and preparation phases

Special Abilities:
- 🎯 Precision targeting system
- 🌀 Area-of-effect spells
- ⚡ Thunder-based attacks
- 🔮 Teleportation mechanics
- 🛡️ Dynamic difficulty scaling

### 💎 Magical Items
Collect and use powerful artifacts:
- ⚡ Thunder Strike
- ❄️ Ice and Fire
- 🌀 Freeze Enemies
- 💚 Healing
- ⭐ Buff System
- 🎯 Status Ailments

### 🏟️ Dynamic Arenas
Epic battle environments:
- 🌊 Blue state with ethereal effects
- 🔥 Fire state with thunder attacks
- 🎮 Interactive state system

### 🛠️ Technical Features
- ♻️ Object pooling for smooth performance
- 🤖 State machine for intelligent AI
- 📦 Scriptable Objects for flexible item system
- 🎨 Universal Render Pipeline (URP)
- 🎮 Customizable Input System

## 🚀 Requirements

- ⚙️ Unity 2022.3 LTS or later
- 🎨 Universal Render Pipeline package
- 🎮 Input System package
- 📝 TextMesh Pro package

## 📁 Project Structure

```bash
Assets/
├── 🎬 Animation/    # Animation files
├── 🎨 Graphics/     # Visual assets
├── 💾 ItemData/     # Scriptable Objects
├── 🎭 Materials/    # Material files
├── 📦 Prefabs/      # Game objects
├── 📚 Resources/    # Runtime assets
├── 🎮 Scenes/       # Game scenes
├── 📝 Scripts/      # C# scripts
│   ├── 🎯 Ailments/ # Status effects
│   ├── 🏟️ ArenaState/# Arena system
│   ├── 👾 Enemy/    # Enemy AI
│   │   └── 👿 BringerOfDeath/  # Boss scripts
│   ├── 🦸‍♂️ Player/   # Player mechanics
│   ├── 💎 Item/     # Item system
│   └── ♻️ ObjectPool/# Pooling system
└── ⚙️ Settings/     # Configuration
```

## 🎮 Installation

1. 📥 Clone the repository
```bash
git clone https://github.com/yourusername/role-playing-game.git
```

2. 🚀 Open in Unity 2022.3+
3. 📦 Install required packages:
   - 🎨 Universal Render Pipeline
   - 🎮 Input System
   - 📝 TextMesh Pro
4. 🎯 Open main scene from `Assets/Scenes/`

## 🛠️ Development

### 🦸‍♂️ Adding Player States
```csharp
public class NewPlayerState : PlayerState
{
    public override void Enter()
    {
        // State initialization
    }

    public override void Update()
    {
        // State behavior logic
    }

    public override void Exit()
    {
        // Cleanup
    }
}
```

### 💎 Adding New Items
```csharp
public class NewEffect : ItemEffect
{
    public override void ExecuteEffect(Transform target)
    {
        // Implement effect logic
    }
}
```

### 👿 Creating New Enemy States
```csharp
public class NewEnemyState : EnemyState
{
    public override void Enter()
    {
        // State entry logic
    }

    public override void Update()
    {
        // State behavior
    }

    public override void Exit()
    {
        // Cleanup logic
    }
}
```

### 🏟️ Creating Arena States
```csharp
public class NewArenaState : StateInfo
{
    private void OnEnable()
    {
        // Initialize state
    }
}
```

## 🎮 Controls

Configure in `InputSystem_Actions`:
- ⌨️ Keyboard & Mouse (default)
- 🎮 Gamepad support

## 🚀 Build

1. ⚙️ Set platform in Build Settings
2. 📝 Add scenes to build
3. 🎯 Configure Player Settings
4. 🚀 Build and run!

## 🤝 Contributing

1. 🔱 Fork repository
2. 🌟 Create feature branch
3. 💫 Submit pull request

## 📜 License

This project is under the MIT License - see [LICENSE](LICENSE) for details

---
Made with ❤️ by our awesome team!