# MathKingdom3D



## Overview

Math Kingdom 3D is a three-dimensional adaptation of the original Math Kingdom puzzle-platformer, developed using Unity and C#.

The project preserves the mathematical objectives of the original game while introducing three-dimensional exploration, procedural environments, terrain generation, pathfinding, and autonomous character behavior.

Players must explore the environment, collect numerical objects, reach the exact target sum, and restore the Number Gate.

## Game Concept

The game takes place in a kingdom affected by a mysterious mathematical storm that has scattered numerical energy throughout the world.

The player must explore the environment, overcome obstacles, and collect the correct combination of numbers to restore the kingdom's magical gate.

Unlike the original 2D version, the 3D adaptation allows movement across an open terrain, introducing spatial awareness and additional exploration opportunities.

## Gameplay

The main gameplay loop consists of:

1. Exploring the three-dimensional environment.
2. Locating numerical collectibles.
3. Selecting the correct combination of numbers.
4. Navigating obstacles.
5. Reaching the required target sum.
6. Finding the exit gate before time runs out.

The player must combine mathematical thinking with navigation, exploration, and strategic decision-making.

## Controls

| Action | Control |
|---|---|
| Move forward | W / Up Arrow |
| Move backward | S / Down Arrow |
| Move left | A / Left Arrow |
| Move right | D / Right Arrow |
| Jump | Space |
| Restart level | Retry button |
| Return to menu | Level Menu button |
| Increase movement speed | Faster (+) |
| Decrease movement speed | Slower (-) |

On-screen controls are also available.

## Three-Dimensional Environment

The game uses Unity Terrain to construct a three-dimensional environment.

The environment includes:

- Generated terrain.
- Numerical collectibles.
- Obstacles.
- Player starting position.
- Exit gate.
- Autonomous guide character.
- Traversable paths.

The terrain provides an open environment in which players can explore and choose their own routes toward the objective.

## Procedural Level Generation

The game includes a seeded random obstacle generation system.

Instead of relying entirely on a manually constructed environment, the game generates obstacle layouts during initialization.

The generation system uses configurable parameters, including:

- Random seed.
- Grid dimensions.
- Obstacle probability.
- Terrain height.
- Level time limit.

The generation algorithm preserves an accessible route by keeping designated grid areas unobstructed.

Using a seed also allows developers to reproduce a particular obstacle layout, which is useful for debugging and testing.

[Level generation source code](Assets/Scripts/GameBootstrap.cs#L1-L21)

## Pathfinding Algorithm

Math Kingdom 3D implements Breadth-First Search (BFS) to calculate paths through the generated environment.

The environment is represented as a grid containing traversable and blocked cells.

The algorithm:

1. Starts from an initial grid position.
2. Explores neighboring traversable cells.
3. Avoids blocked and previously visited cells.
4. Continues searching until the destination is reached.
5. Reconstructs the shortest available path.

BFS guarantees a shortest path in an unweighted grid when a valid route exists.

For a grid containing V vertices and E edges, its time complexity is O(V + E).

The calculated path is used by the guide character to navigate toward its destination.

[Pathfinding source code](Assets/Scripts/GridPath.cs#L1-L4)

## Finite State Machine

The autonomous guide character uses a finite state machine to manage its behavior.

The state machine separates character behavior into three distinct states.

| State | Description |
|---|---|
| Waiting | The guide waits before beginning its movement. |
| Following | The guide follows the calculated path. |
| Arrived | The guide has reached its destination. |

```mermaid
stateDiagram-v2
    [*] --> Waiting
    Waiting --> Following
    Following --> Arrived
    Arrived --> [*]
```

This architecture makes the guide's behavior predictable, modular, and easier to extend with additional states in the future.

[Guide behavior source code](Assets/Scripts/Guide.cs#L1-L4)

## Physics and Movement

The game uses Unity's three-dimensional movement and collision systems to support exploration and object interaction.

The implemented mechanics include:

- Three-dimensional player movement.
- Jumping and gravity.
- Terrain interaction.
- Obstacle collision.
- Number pickup detection.
- Exit gate interaction.
- Animated visual effects.

The movement system is separated from the mathematical rules, allowing both components to be developed and maintained independently.

## Mathematical Challenge System

The mathematical challenge system manages the numerical objectives of the game.

Players collect numerical objects and must reach the exact target sum required to activate the exit gate.

The system validates collected values and determines whether the player has successfully satisfied the mathematical objective.

This preserves the central educational mechanic of the original Math Kingdom while adapting it to a three-dimensional environment.

## Live Ops

The project includes runtime configuration controls that allow gameplay parameters to be adjusted during an active game session.

The Faster and Slower buttons modify the player's movement speed.

The configuration system also supports loading gameplay parameters from a JSON file.

Configuration file:

`Assets/StreamingAssets/liveops.json`

This demonstrates how gameplay behavior can be dynamically adjusted and provides a foundation for future live events and balancing updates.

## Software Architecture

Math Kingdom 3D follows a modular software architecture.

Each major system is implemented as an independent component with a clearly defined responsibility.

### Main Components

| Component | Responsibility |
|---|---|
| GameBootstrap | Terrain generation, obstacle placement and initialization |
| TerrainPlayer | Three-dimensional player movement |
| Controls | Keyboard and on-screen input |
| GridPath | BFS pathfinding |
| Guide | Autonomous guide behavior and state machine |
| NumberRules | Mathematical validation |
| Session | Game state management |
| KingdomHUD | Gameplay interface and menus |
| Pickup3D | Number collection interactions |
| Pulse | Animated visual effects |
| LiveConfig | Runtime configuration management |

### Source Code

- [GameBootstrap](Assets/Scripts/GameBootstrap.cs#L1-L21)
- [TerrainPlayer](Assets/Scripts/TerrainPlayer.cs#L1-L3)
- [Controls](Assets/Scripts/Controls.cs#L1-L8)
- [GridPath](Assets/Scripts/GridPath.cs#L1-L4)
- [Guide](Assets/Scripts/Guide.cs#L1-L4)
- [NumberRules](Assets/Scripts/NumberRules.cs#L1-L10)
- [Session](Assets/Scripts/Session.cs#L1-L15)
- [KingdomHUD](Assets/Scripts/KingdomHUD.cs#L1-L16)
- [Pickup3D](Assets/Scripts/Pickup3D.cs#L1-L3)
- [Pulse](Assets/Scripts/Pulse.cs#L1-L3)
- [LiveConfig](Assets/Scripts/LiveConfig.cs#L1-L14)

## System Architecture Diagram

```mermaid
flowchart TD
    A[Game Bootstrap] --> B[Terrain Generation]
    A --> C[Obstacle Generation]
    A --> D[Player Controller]
    A --> E[Game Session]
    C --> F[BFS Pathfinding]
    F --> G[Guide State Machine]
    D --> H[Number Pickups]
    H --> I[Number Rules]
    I --> E
    E --> J[Game HUD]
    K[Live Configuration] --> D
```

## Unit Testing

The project includes automated Edit Mode tests using the Unity Test Framework.

The tests cover:

- Exact mathematical target validation.
- Number combination feasibility.
- Game session transitions.
- BFS shortest path calculation.
- Unreachable destination handling.

[Test source code](Assets/Tests/Editor/RulesTests.cs)

To run the tests:

1. Open the project in Unity.
2. Navigate to Window > General > Test Runner.
3. Select EditMode.
4. Click Run All.

## Technologies

- Unity 6
- C#
- Unity Terrain
- Unity 3D Physics
- Breadth-First Search
- Finite State Machines
- Procedural Generation
- Unity Test Framework
- JSON configuration
- WebGL
- Git and GitHub

## Project Structure

```text
MathKingdom3D/
├── Assets/
│   ├── Editor/
│   ├── Scenes/
│   ├── Scripts/
│   ├── StreamingAssets/
│   └── Tests/
├── Packages/
├── ProjectSettings/
└── README.md
```

## Running the Project

1. Clone or download the repository.
2. Open Unity Hub.
3. Add the project folder.
4. Open the project using Unity 6.
5. Wait for Unity to import the required packages.
6. Open the Main scene.
7. Press Play.

If necessary, generate the Main scene using the available project editor menu.

## WebGL Build

The project can be built for web browsers using Unity's Web platform.

Browser compatibility, terrain rendering, shaders, and gameplay behavior should be verified independently from the Unity Editor.

## Future Development

Potential improvements include:

- Additional procedurally generated environments.
- More advanced mathematical challenges.
- Additional autonomous characters.
- Expanded state machines.
- More sophisticated navigation algorithms.
- Dynamic environmental events.
- Improved terrain textures and visual effects.
- Additional exploration and progression mechanics.

## Conclusion

Math Kingdom 3D demonstrates how an existing two-dimensional educational game can be adapted into a three-dimensional environment while preserving its original gameplay concept.

By combining mathematical challenges, procedural generation, terrain exploration, BFS pathfinding, finite state machines, and modular software architecture, the project provides a foundation for a more advanced educational adventure game.

Link to ITCH - https://yvvvvvv.itch.io/mathkingdom3d
