# OXIDE OLD — Island World Blueprint

## Reference scope
This is an original Unity recreation brief informed by publicly documented early Oxide: Survival Island features. It is not an extracted copy of the original game map or its proprietary assets.

## World layout
- One continuous island surrounded by ocean.
- A central temperate woodland forms the main navigation landmark.
- A colder highland region occupies one outer side of the island, with rocky slopes, sparse trees, and colder visual atmosphere.
- A warmer lowland region occupies the opposite side, with dry ground, scrub vegetation, and exposed rock.
- A coastal road and several dirt tracks connect the main landmarks.
- Beaches, coves, cliffs, and shallow-water shelves break up the coastline.

## Landmark zones
1. **Central Forest** — dense mixed trees, undergrowth, clearings, and natural resource clusters.
2. **Gas Station District** — roadside service buildings, forecourt, parking area, signage, and nearby loot-container set dressing.
3. **Abandoned Bases** — several distinct small compounds placed away from the main road, each with a recognizable silhouette.
4. **Coastal Settlements** — scattered cabins, docks, storage sheds, and beach access paths.
5. **Cold Highlands** — elevated terrain, rock outcrops, sparse conifers, and a colder color palette.
6. **Hot Lowlands** — dry grass, scrub, dusty tracks, and warmer lighting.
7. **Interior Ruins** — small abandoned structures and clearings used as exploration points.

## Terrain and navigation
- Build the island from a single Unity Terrain with sculpted elevation and a separate ocean surface.
- Use a readable highland ridge and central forest as distant navigation silhouettes.
- Keep the gas station visible from at least one connecting road.
- Connect every landmark with a primary loop road plus secondary footpaths.
- Avoid a perfectly circular coastline; use bays, narrow points, coves, and uneven headlands.
- Add natural transitions between the three climate zones rather than hard biome borders.

## Unity implementation order
1. Block out the full island footprint and coastline.
2. Sculpt hills, ridges, valleys, beaches, and shallow coves.
3. Add the ocean, shoreline materials, and distance fog.
4. Paint temperate, cold, and hot terrain layers.
5. Place the road loop and landmark footprints.
6. Add licensed or original trees, rocks, grass, and building assets.
7. Add resource spawn areas and visual navigation landmarks.
8. Optimize terrain details, foliage density, LODs, and occlusion.

## Asset and copyright rule
Use original models or assets with licenses that permit use in this project. Do not extract proprietary meshes, textures, maps, or source files from the original game or third-party games.

## Accuracy note
Public descriptions support the presence of an expanded map, ocean, forest, gas station, bases with loot barrels, and cold/temperate/hot biomes. They do not establish the exact 2022 map coordinates or full terrain layout. Treat placement and proportions as a reconstruction target to refine against legitimate visual references.
