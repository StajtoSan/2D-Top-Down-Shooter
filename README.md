# 2D-Top-Down-Shooter
A collection of C# scripts and gameplay mechanics from my personal Unity 2D Top-Down Action game project, featuring custom room management, player controls, and physics systems.

## About the Project
This project serves as a primary sandbox for practically learning game architecture, 2D physics, vector math, and gameplay loops in the Unity engine. To protect future commercial release plans, this repository contains the core logic layer (C# scripts) rather than private art assets or level design files.

## System Architecture & Modules

### 1. Room Management
* **Room.cs**: Manages room states, detects the player, and tracks active enemies using a `HashSet<int>` via their instance IDs to prevent duplicate counting during overlapping triggers[cite: 24].

### 2. Movement, Physics, and Combat
* **PlayerControler.cs**: Handles player movement inputs, active speeds, dash mechanics with cooldowns and invincibility windows, and visual hit flashing via sprite renderer colors[cite: 22].
* **PlayerBullet.cs**: Drives bullet movement relative to pause states, collision instantiation, enemy damage recognition calls, and destruction upon becoming invisible[cite: 21].
* **PlayerDamageRecognition.cs**: Acts as a bridge to forward hit direction and knockback values to the player controller[cite: 23].

### 3. Views and Directional Controllers
* **StorkDissableController.cs**: Dynamically activates and deactivates different directional player view objects (side, up, front, diagonal variants) based on movement inputs and mouse coordinates[cite: 26].

### 4. UI, Game Loop, and Screens
* **UIcontroller.cs**: Manages health sliders, health icons, color tinting, alpha cross-fading for death and win screens, level start sequences, and pause menu toggles[cite: 27].
* **VictoryScreen.cs**: Resets time scale, handles delay timers for input prompts, and loads the main menu scene[cite: 28].

### 5. Visual Juice and Optimization
* **SpriteSortOrder.cs**: Dynamically calculates and assigns sprite sorting orders based on the negative Y position for top-down depth accuracy[cite: 25].

## License
Distributed under the **None** option (All Rights Reserved) for portfolio viewing purposes only.
