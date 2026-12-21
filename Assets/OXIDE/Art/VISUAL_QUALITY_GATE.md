# OXIDE OLD — Final Visual Quality Gate

## Non-negotiable player-facing rule
The player must never see primitive placeholder geometry as finished game content. No cubes, capsules, spheres, flat colored blocks, greybox buildings, low-detail placeholder trees, or debug props in any player-facing build.

## Target experience
The first playable view should feel like entering a polished first-person survival island inspired by the 2022-era OXIDE: Survival Island presentation. The visual reference is the original 2022 game, not a generic survival-game island.

## Required production assets
Use complete, detailed, textured 3D assets with appropriate scale, UVs, PBR materials, normal/roughness maps where available, and believable wear:
- First-person arms/hands and a detailed starter tool, with proper animations.
- Natural terrain with sculpted shoreline, beaches, cliffs, hills, forest clearings, and biome transitions.
- Individual tree, bush, grass, rock, driftwood, and ground-cover assets; avoid repeated obvious copies.
- Detailed buildings and landmarks based on verified OXIDE 2022 visual references, including the gas-station area and abandoned settlement/base structures where supported by references.
- Ocean, shoreline foam/wet sand treatment, sky, clouds, atmospheric fog, and coherent daylight.
- Survival resources, containers, pickups, clothing, backpack, and equipment models.

## Asset and reference policy
Use original assets made for OXIDE OLD or assets with a license that permits use in this project. Public screenshots and gameplay footage may guide proportions, layout, colors, and composition. Do not extract or redistribute proprietary game files, models, textures, audio, or source code.

## Rendering and performance
Choose URP or HDRP only after checking the target PC GPU. Use high-quality lighting, shadows, reflection probes, occlusion culling, LODs, GPU instancing, and texture streaming as appropriate. High visual quality must not come at the cost of an unplayable frame rate.

## Current generator status
The procedural island generator is a layout/terrain foundation only. It is NOT the final art pass and must not be presented as finished OXIDE 2022-quality visuals. Replace its placeholder presentation with production assets before calling the island complete.

## Acceptance test
A new player should see a believable, detailed survival world immediately. If a visible object reads as a primitive placeholder or a greybox, the visual acceptance test fails.
