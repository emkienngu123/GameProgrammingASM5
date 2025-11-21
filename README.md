# Multi-TPS Game

A Third-Person Shooter (TPS) game built with Unity, featuring multiplayer capabilities and advanced animation systems.

## Overview

This project is a multiplayer third-person shooter designed to demonstrate robust netcode implementation and high-fidelity character animations. It utilizes Unity's latest technologies to provide a smooth and responsive gameplay experience.

## Key Features

### 🌐 Netcode
Powered by **Unity Netcode for GameObjects (NGO)**, ensuring a synchronized multiplayer experience.
- **Server-Authoritative Architecture**: Prevents cheating and ensures game state consistency.
- **Client-Side Prediction**: Provides responsive movement and actions for players.
- **Lag Compensation**: Hit detection that feels fair even with latency.

### 🏃 Full Animation System
Leverages **Unity Animation Rigging** and advanced state machines for realistic character movement.
- **Procedural Animation**: Adjusts foot placement and body posture based on terrain.
- **Aim Offsets**: Dynamic upper body movement to follow the player's aim direction.
- **Smooth Transitions**: Blends between locomotion, combat, and interaction states seamlessly.

## Getting Started

### Prerequisites
- **Unity Version**: 2022.3 LTS (Recommended)
- **Git**: For version control.

### Installation

1.  **Clone the Repository**
    ```bash
    git clone <repository-url>
    ```

2.  **Open in Unity Hub**
    - Open Unity Hub.
    - Click **Add** and select the cloned `GameProgrammingASM5` folder.
    - Open the project (this may take a few minutes to import assets).

### Development Workflow

#### Running the Game Locally
To test multiplayer functionality locally, you can use a tool like [ParrelSync](https://github.com/VeriorPies/ParrelSync) or build a standalone executable.

**Method 1: Build and Run (Recommended for Testing)**
1.  Go to `File > Build Settings`.
2.  Select your platform (Windows/Mac).
3.  Click **Build And Run**.
4.  Once the build opens, play as the **Host** or **Server**.
5.  In the Unity Editor, press **Play** to join as a **Client**.

**Method 2: Editor Testing**
- You can test single-player or host mode directly in the editor by pressing **Play**.
- Use the in-game UI to select **Start Host**, **Start Server**, or **Start Client**.

## Project Structure
- `Assets/Scripts`: Core game logic and systems.
- `Assets/Prefabs`: Reusable game objects (Characters, Weapons, UI).
- `Assets/Scenes`: Game levels and menus.
- `Packages`: Project dependencies (Netcode, Input System, etc.).

## Contributing
1.  Create a new branch for your feature (`git checkout -b feature/amazing-feature`).
2.  Commit your changes (`git commit -m 'Add some amazing feature'`).
3.  Push to the branch (`git push origin feature/amazing-feature`).
4.  Open a Pull Request.