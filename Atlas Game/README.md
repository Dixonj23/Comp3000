# Atlas — COMP3000 Project README

## Project Overview

**Atlas** is a third-person melee combat game prototype developed for the COMP3000 project. The project was created as a vertical slice rather than a full game, with the main focus placed on combat systems, enemy behaviour, limb-based damage, and a staged boss encounter.

The main design idea behind Atlas is that combat should feel physically connected to the enemy’s body. Instead of enemies only using a single health value, the prototype includes a limb damage and detachment system where body sections can be damaged, visually affected, disabled, or detached. This creates stronger feedback for the player and makes combat feel more physical.

## Key Features

- Third-person melee combat system
- Player and enemy attack behaviour
- Attack data / attack database system
- Enemy dodging and movement behaviour
- Collision-aware attack movement
- Limb-based damage system
- Injury effects for damaged body sections
- Limb detachment with renderer, collider, and prefab support
- Support for multiple renderers per limb section
- Support for multiple dropped prefabs per section
- Juggernaut enemy with armour-based setup
- Boss enemy with stage-based behaviour
- Scene reset when the player or boss dies
- Poster and visual concept development for presentation

## Tools and Technologies

The project was developed using:

- Unity
- C#
- Unity Animator
- Skinned Mesh Renderers
- Unity Colliders and physics checks
- Prefabs and reusable GameObjects
- Scene management
- Generative AI tools for coding support, debugging, visual ideation, and report structuring

## Development Summary

The project began with the development of a core combat system. This included player attacks, enemy combat behaviour, dodging, damage handling, and death states. As the project developed, the focus shifted towards making combat feel more physical through a limb damage system.

The limb detachment system became one of the main technical features. It was expanded during development to handle multiple renderers, multiple dropped prefabs, injury effects, and collider management. This allowed more complex enemy setups, such as the juggernaut enemy and the staged boss.

The boss encounter was designed to demonstrate how limb damage could affect gameplay. The boss cannot dodge in Stage 1, gains access to dodging in later stages, and can be defeated in Stage 3 if its hips are broken. This makes the boss fight directly connected to the project’s physical damage system.

## Testing and Issues

Several issues were discovered and improved during testing:

- Attack movement originally allowed characters to clip through the environment.
- Some detached limbs disappeared visually but left colliders active.
- Some dropped prefabs had incorrect origins or scale.
- Some armour meshes were difficult to detach because one renderer controlled multiple body parts.
- Changing animations to Humanoid caused animation problems.
- The boss experienced limb stretching issues linked to Animator or Skinned Mesh Renderer behaviour.
- Build/export errors had to be fixed before creating an executable version.

These issues helped shape the final prototype and highlighted the importance of iteration, clean prefab setup, and repeated playtesting.

## Generative AI Use

Generative AI tools were used during the project to support development. They helped with script planning, debugging Unity issues, generating visual ideas for the poster, writing a teaser paragraph, and structuring the project report.

AI outputs were not used without checking. Any code or technical suggestions had to be tested and adapted inside Unity. The final implementation decisions were based on whether the solution worked correctly in the project.

## Future Development

Future work on Atlas could include:

- Improved animation blending
- Stronger hit reactions
- Sound effects and impact feedback
- More enemy types
- More detailed boss stages
- Improved UI
- Better level and arena design
- Cleaner asset and prefab pipeline
- Expanded use of limb damage to affect enemy behaviour

## Conclusion

Atlas successfully demonstrates a third-person combat prototype built around physical enemy damage. Its strongest feature is the connection between combat, limb damage, and boss behaviour. The project provides a strong foundation for a larger action game where physical damage affects not only how enemies look, but also how they behave.
