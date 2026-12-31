# Warsha environment • Phase 3B

## 1. Reference survey

Reference commit `5011a3c` on Unity 6000.7.1f1 with URP 17.7.0 and Pipeline 1.2.0. Keep `Assets/Ahwa2006.unity` as the active scene during integration. Its Player, Giza, Street camera, Afternoon sun and audio listener own the session. Do not run BuildAhwa.Create to extend the environment. It writes the original scene and generated assets.

### Footprint in metres

These bounds come from the local vertices plus group origins in Tools/Ahwa.bin. They include trim and overhangs. They do not describe free floor space.

| Group | X range | Z range | Height at top | Triangles |
| --- | --- | --- | --- | --- |
| Ahwa_01 | −5.11 to 7.11 | −2.48 to 9.12 | 4.75 | 7,588 |
| Terrace_01 | −11.65 to −4.81 | −2.84 to 5.05 | 3.81 | 9,152 |
| Garden_01 | −22.50 to −5.50 | −3 to 13 | 1.16 | 16,846 |
| Cyber_01 | 6.89 to 15.11 | −0.23 to 9.12 | 4.18 | 15,140 |
| Skyline_01 | −86.83 to 86.83 | −18.30 to 49.96 | 12.69 | 282,484 |

Git LFS verified all 265 objects. `python Tools/check.py` found 72 groups, 232 meshes, 19 surfaces, 1,303,878 triangles and 12 table seats. The serialized scene has 232 mesh renderers and 126 mesh colliders. Seated and Ziad_body alone account for 743,720 archived triangles. Runtime visibility varies with pose and camera. Profile the skyline separately before adding distant geometry.

### Integration constraints

- Cafe.Walk resets the player outside X ±31, Z −17 to 16 or below Y −2. Spawn is (0.32, 0.04, −5.44). Keep new routes inside those limits. The controller has a 0.26 m radius, 1.76 m height and 0.19 m step offset. Check stairs, camera clearance and door approaches.
- Keep all twelve seat and cup pairs in Assets/Art/Seats.json clear. Interaction uses a 1.6 m search and an approach-side test. Keep the server path from (1.5, 0, 5.8) open.
- Arcade.Station divides the aisle at X 11 within X 9.72–12.28 and Z 0.68–8.30. Preserve five stations per side at 1.4 m intervals. The sound system positions computers at X 9 and 13.
- StreetLife moves two vehicles along X and animates 13 neighbours. Preserve the two pedestrian tracks between X −15 and 16. Cafe.Start already animates Fan_ children. Keep new activity local to the additive scene.
- AhwaClock drives RenderSettings.sun and shader globals _AhwaNight and _AhwaCars. Use the existing clock. NeighborhoodAudio.Place accepts position, near and far radii, gain and bus. Respect the existing mixer preferences and avoid doubling loops at the garden, street, TV and computers.
- The generator groups geometry by surface, with Fittings_01 spanning multiple venues. Test selective replacements in a preview before suppressing any geometry. Disabling a whole group can also remove collision or unrelated furniture.

### Play Mode evidence

Frames advanced from 747 to 841. The console reported zero errors and one legacy Input Manager warning. Five inspected views showed the striped awning, turquoise café tile, twin football screens, ten beige CRTs, a garden pyramid sightline and a continuous roofline. The terrace post masks part of the garden from the entrance. A passing neighbour visually overlaps the avatar at spawn. Preserve the existing controller and route logic and flag the overlap to gameplay. The road ends abruptly in the distance. Keep new roof access away from the garden sightline.

## Roadmap

1. Verified reference survey and Play Mode baseline.
2. Establish additive environment and reusable prefabs. Two scenes running at frame 238, zero errors. Checked garden seating from two angles. Quarter.Build regenerates the scene and prefab meshes, replacing manual edits. Keep a checkpoint before rebuilding.
3. Fit the tea counter and rear service annex. Four Play Mode views at frame 327, zero errors. Kitchen and washroom open onto the rear lane. Existing café seats and fixtures remain. Staff access is visual only.
4. Frame the street with a viaduct, laundry, utilities and parked vehicles. Both street directions inspected. Clean live console at frame 244 after restarting Play Mode. Distant bridge geometry is scenery beyond the reset boundary.
5. Add garden basin, planters and lamps. Verified the clear central pyramid view and path from two final angles at frame 240. The western seat has a more limited view through trees.
6. Fit ten cyber stations and reception. Both rows and central aisle inspected at frame 281. CyberStation includes standalone CRT hardware disabled on reference overlays. Original monitor art and input remain in place.
7. Open three market interiors and add Arabic shop signs. Verified all three signs and the garden entrance at frame 250. The cyber price sign shares the hand-set atlas. Shop counters have anchors for future interaction.
8. Connect market stairs to a secluded residential roof. A temporary controller with player dimensions climbed both flights to Y 12.29 and cleared the landing. Checked the tank, laundry, street and pyramid views. Existing foliage protrudes from a rear wall beside the stairs.
9. Animate local market routines, delivery bike, cat, birds and steam. Observed the bakery approach from Z 14 to 12.96 and inspected the seller and cat. Decorative people use existing static poses with motion and turns. No skeletal walk cycles, gameplay collision or shared state.
10. Follow the shared clock and add three spatial loops. Night views checked at frame 425. Three active original mono loops use linear falloff and the Environment volume. Gain and near–far metres are RoofWind 0.32 2–11, OvenFan 0.29 1–6 and Cooler 0.16 1–5. Shader pools approximate local light without a separate clock or light bake.
11. Pending performance and collision checks.
12. Pending integration review and pull request.
