# OXIDE OLD — 2022 Visual Reference Specification

## Target
Recreate the visual identity of **Oxide: Survival Island as it appeared in 2022**, not a generic tropical survival island. This is an original implementation using newly created or properly licensed assets; original game files, models, textures, and code are not copied.

## Historical reference points
The March 25, 2022 gameplay description documents an expanded island map with woodlands, ocean, a gas station, bases and loot barrels; three climate regions (cold, temperate and hot); and improved sky graphics. These are the baseline landmarks and environmental cues for this project.

Reference:
- 2022 gameplay description: https://www.youtube.com/watch?v=V-Z8MGip4MU
- 2022 gameplay footage: https://www.youtube.com/watch?v=wl2VuIuyhyo

## Visual direction
- **Overall look:** grounded, slightly rugged mobile-survival realism from the 2021–2022 period. Avoid cartoon proportions, glossy fantasy styling, oversized props, and clean modern architecture.
- **Terrain:** broad irregular landmass, believable coast shelves, rocky headlands, low rolling hills, worn paths, exposed soil, and distant high ground. The shoreline must read as a continuous island surrounded by open ocean.
- **Cold biome:** muted grey-green rock, sparse cold-climate vegetation, cooler fog and lighting.
- **Temperate biome:** dense mixed woodland, grass, dirt, bushes, scattered rocks, and natural shade.
- **Hot biome:** dry ochre soil, pale grass, scrub, sun-bleached rock and warmer atmospheric colour.
- **Landmarks:** a recognizable roadside gas station, abandoned base compounds, scattered loot barrels, woodland clearings, and coastal approach points. Their placement must be deliberate and readable from the map.
- **Sky and lighting:** natural daylight, atmospheric distance, soft cloud cover, restrained colour grading, and a visible day/night lighting foundation.
- **Materials:** physically based roughness/normal detail for soil, rock, wood, concrete, metal, sand and water. Avoid flat single-colour surfaces.
- **Vegetation:** varied tree silhouettes, non-uniform scale and rotation, layered ground cover, and biome-appropriate density. Avoid repeated obvious clones.
- **World dressing:** weathering, broken fences, debris, utility structures, worn signage, rocks and small environmental clutter. Keep the scene believable and navigable.

## Quality bar
The current procedural island generator is only a **terrain/layout foundation**. It is not yet a visual match and must not be presented as finished. Final quality requires detailed licensed or original 3D assets, authored terrain materials, foliage placement, landmark meshes, water shading, lighting/post-processing, LODs and collision.

## Implementation order
1. Replace the generic terrain silhouette with a reference-guided island outline and coastline.
2. Establish the three biome regions and their material/vegetation transitions.
3. Build the gas station and abandoned base landmarks to match the 2022-era visual language.
4. Populate woodland, rocks, ground cover, barrels and coastal dressing.
5. Finish water, sky, lighting, fog, shadows, terrain blending and distance LODs.
6. Validate the result against the 2022 reference footage from multiple camera angles.

## Important
Use public footage and screenshots as visual references only. Do not extract or redistribute proprietary game assets.
