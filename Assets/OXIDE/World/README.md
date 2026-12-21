# OXIDE OLD — Island scene generator

This editor tool creates the first full-island 3D terrain/layout foundation for the OXIDE OLD Unity project.

## Generate the scene
1. Open the repository as a Unity 6 project and allow Unity to import the scripts.
2. In Unity, open **OXIDE OLD → World → Generate 2022 Island**.
3. Confirm the dialog.
4. Open `Assets/OXIDE/Scenes/OxideIsland2022_Blockout.unity`.

## What it creates
- A large, irregular island terrain mesh (about 1.2 km across).
- Natural coastline falloff, hills, a northern highland ridge, and varied terrain.
- Vertex-colour zones for temperate, colder highland, and warmer lowland regions.
- Deep ocean surface, a winding dirt-road loop, daylight, and atmospheric fog.
- Named landmark guide objects for the gas station district, forest, abandoned base, coastal settlement, cold highlands, hot lowlands, and interior ruins.

## Important visual status
This is a procedural terrain and layout foundation, not a finished photorealistic recreation. It intentionally does not invent or extract the original 2022 game's proprietary map, meshes, textures, or buildings. To reach a professional visual match, add properly licensed high-detail environment assets (rocks, trees, grass, gas station, cabins, industrial props), then tune landmark positions against verified 2022 gameplay/map references.

The generated scene is saved as a new scene and does not overwrite the existing sample scene.
