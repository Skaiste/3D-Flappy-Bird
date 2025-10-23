# 3D Flappy Bird - Unity Game

## Overview

This is a 3D adaptation of the classic Flappy Bird game built in Unity 2022.3 LTS. The game features a unique spherical world where the bird character navigates around a planet, avoiding obstacles while maintaining the core mechanics of the original Flappy Bird gameplay.

## Game Features

### Core Mechanics
- **Spherical World Navigation**: The bird moves around a 3D planet surface instead of traditional 2D side-scrolling
- **Radial Movement**: Players can move the bird sideways around the planet using A/D keys or arrow keys
- **Jump Mechanics**: Space bar makes the bird jump radially outward from the planet surface
- **Gravity System**: Realistic gravity pulls the bird back toward the planet surface
- **Obstacle Avoidance**: Navigate through pipes that spawn at various positions around the planet

### Technical Features
- **Dynamic Camera System**: Third-person camera that follows the bird with smooth movement
- **Planet Spinning**: The planet rotates to create forward movement illusion
- **Smart Obstacle Spawning**: Pipes spawn ahead of the player at randomized positions
- **Automatic Cleanup**: Obstacles despawn when they're no longer visible to optimize performance
- **Score System**: Points are awarded for successfully passing through pipe gaps

## Game Architecture

### Scripts Overview

1. **BirdPlayerScript.cs** - Main player controller
   - Handles radial movement around the planet
   - Manages jump mechanics with gravity
   - Controls bird orientation and surface alignment
   - Handles collision detection for game over

2. **LogicScript.cs** - Game state management
   - Manages scoring system
   - Handles game over state
   - Controls UI elements and scene transitions

3. **PipeSpawnerScript.cs** - Obstacle generation
   - Spawns pipes at calculated positions around the planet
   - Uses spherical coordinates for proper placement
   - Implements timing and positioning algorithms

4. **PipeScript.cs** - Obstacle behavior
   - Maintains proper orientation on the planet surface
   - Handles pipe alignment with planet rotation

5. **MiddlePipeScript.cs** - Scoring trigger
   - Detects when bird passes through pipe gaps
   - Triggers score increment

6. **PipeDespawner.cs** - Performance optimization
   - Removes pipes when they're behind the camera
   - Implements visibility-based cleanup

7. **FollowPlayerScript.cs** - Camera system
   - Smooth camera following with configurable distance
   - Maintains proper orientation relative to planet surface

8. **PlanetSpinner.cs** - World rotation
   - Rotates the entire planet to create forward movement
   - Calculates appropriate rotation axis based on bird movement

## Assets and Resources

### 3D Models and Animations
- **Quirky Series Birds Bundle**: Professional bird character with extensive animations
- **Shapekey Animations**: Eye expressions, emotions, and visual effects
- **Low-poly Assets**: Stylized grass textures and environmental elements

### Materials
- **Floor Material**: Planet surface texture
- **Pipe Materials**: Obstacle textures with edge highlighting
- **Stylized Textures**: 4K resolution floor tiles and environmental textures

### Input System
- **Input Actions**: Modern Unity Input System integration
- **Keyboard Controls**: A/D for lateral movement, Space for jumping
- **Configurable Input**: Easy to modify control schemes

## Technical Specifications

- **Unity Version**: 2022.3 LTS (6000.2.5f1)
- **Rendering Pipeline**: Built-in Render Pipeline
- **Physics**: 3D Physics with custom gravity implementation
- **Animation**: Unity Animator with shape key animations
- **UI System**: Unity UGUI for score display and game over screens

## Game Controls

- **A/D Keys or Arrow Keys**: Move bird sideways around the planet
- **Space Bar**: Jump radially outward from planet surface
- **Automatic**: Camera follows bird smoothly

## Development Notes

This project demonstrates advanced 3D game development concepts including:
- Spherical coordinate systems
- Custom gravity and physics
- Dynamic obstacle spawning
- Performance optimization through object pooling
- Smooth camera systems
- Modern Unity Input System integration

The game successfully translates the 2D Flappy Bird mechanics into an engaging 3D spherical world while maintaining the core challenge and gameplay feel of the original.
