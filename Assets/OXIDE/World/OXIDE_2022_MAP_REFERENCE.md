# OXIDE OLD — 2022 Island Map Reference

## Goal
Reconstruct an original Unity island environment that evokes OXIDE: Survival Island around the 0.3.5 Alpha era (April 2022). This is a reference-led recreation, not a claim to reproduce the original game's proprietary map files.

## Source-backed facts
- The 0.3.5 Alpha update dated 25 April 2022 announced a larger island map, grass, and player-placed navigation markers. Reference: https://www.youtube.com/watch?v=UlinH0JxGRM
- Historical public descriptions of the 2022 game identify forests, ocean/coastline, a gas station, bases with loot drums, and cold / temperate / warm biomes. These are useful landmark/biome leads, but not proof of exact coordinates.
- The official OXIDE channel later announced procedural maps where terrain, points of interest, and biome sizes vary. Therefore, a single fixed modern map should not be presented as the exact 2022 layout.

## Map reconstruction rules
1. Do not use unrelated game's maps or fan-made tactical maps as OXIDE references.
2. Do not invent exact landmark coordinates and call them original.
3. Build a large, continuous island with readable coastline, natural hills/valleys, forest cover, and smooth transitions between three broad climate regions: cold, temperate, and warm.
4. Include recognizable survival-world landmark types as original equivalents: gas station, abandoned bases, small settlement, forest clearings, and resource/loot points.
5. Keep a reference/verification status on each point of interest: verified, historical-description, or placeholder.
6. Use original meshes/materials or properly licensed assets; do not extract proprietary game assets.

## First implementation pass
- Replace the circular arena-like terrain silhouette with an irregular, elongated island silhouette.
- Create a natural coastline and shallow coastal shelf.
- Separate cold highlands, temperate forest belt, and warm lowlands using terrain masks.
- Add a connected road network and clearly named POI markers.
- Make terrain biome colors render correctly with a vertex-color-capable material/shader.
- Keep all map data and POI placement editable in Unity.

## Verification needed before claiming a close map match
A reliable overhead screenshot or map view from OXIDE 0.3.5 Alpha is still needed to verify the coastline, road paths, and exact POI positions. Until then, the scene is a historically informed reconstruction, not an exact copy.
