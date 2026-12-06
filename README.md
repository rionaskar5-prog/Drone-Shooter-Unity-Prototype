# Drone Shooter


Unity 3D prototype: a player-controlled drone flies through an environment,
fires missiles, and fights patrolling NavMesh enemy soldiers.
Built for the iPAGE Group Unity Developer Intern assessment.

**Unity version: 6.3**

## Controls
| Key | Action |
|---|---|
| W / A / S / D | Move forward / left / back / right |
| Q / E | Ascend / Descend |
| Mouse | Turn and aim |
| Space | Fire missile |
| Esc | Release cursor |
| R | Restart after the drone is destroyed |

## Features Implemented
- Rigidbody-based drone with smooth movement and a third-person follow camera
- Missile prefab with collision detection, area damage, explosion particles and sound
- Enemy soldiers patrolling waypoints using NavMesh
- Detection by range and raycast line of sight; enemies stop, aim and shoot, then resume patrol
- Tagged "Target" dummy objects that can be destroyed
- Drone health, game over screen and restart
- Audio and particle effects (muzzle flash, missile trail, explosions)

## Project Structure
- `Assets/Scripts`: DroneController, CameraFollow, DroneShooter, Missile, Health, EnemyAI, EnemyBullet, GameManager
- `Assets/Prefabs`: Missile, MissileExplosion, EnemyBullet, Enemy, Target

## Known Bugs / Limitations
- Enemy AI Locates Drone through walls and keeps shooting wall
- Placeholder drone model
- No Graphics/Material

## Screenshots
![Gameplay](Screenshots/gameplay.png)
![Enemy attack](Screenshots/enemy.png)

## Credits
- [Soldier model: [source](https://assetstore.unity.com/packages/3d/characters/low-poly-soldiers-demo-73611)]
- [Sounds: [source and licence](https://freesound.org/people/GeorgeHopkins/sounds/537236/), [source and licence](https://freesound.org/people/Jarusca/sounds/521377/), [source and licence](https://freesound.org/people/theplax/sounds/560580/), [source and licence](https://freesound.org/people/smill.and.welson/sounds/858377/)]
