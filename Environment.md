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
11. Profile five views and widen the rooftop approach. All eight ground probes passed. Verified both stair flights from the lane and inspected all five renders. Target hardware confirmation remains open.
12. Add preview validation and integration instructions. Runtime unload and reload passed with one camera and ten stations. Draft review only. See the remaining art and hardware checks below.

## Editor performance sample

Ryzen 7 5800H, RTX 3060 Laptop, 16 GB. Use Warsha → Profile environment in Play Mode with both scenes loaded. The camera draws to a 1920 × 1080 render texture. Each position warms up for 60 frames and samples 150 uncapped frames. The CSV and PNGs go to Logs. These short Editor runs include editor overhead and exclude presentation costs. They cannot certify sustained 60 FPS on a GTX 1660 SUPER.

| View | FPS | p95 ms | Draw calls | Triangles | Process CPU % | GPU frame ms | GC0 |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Entrance | 296.0 | 3.97 | 429 | 1,895,738 | 15.8 | 1.02 | 0 |
| Garden | 282.6 | 4.43 | 65 | 675,044 | 12.0 | 0.59 | 1 |
| Cyber | 248.3 | 4.09 | 204 | 876,610 | 11.8 | 1.11 | 0 |
| Market | 266.8 | 4.87 | 358 | 1,691,722 | 21.0 | 1.12 | 0 |
| Roof | 231.0 | 6.61 | 299 | 1,641,290 | 14.4 | 1.23 | 0 |

Unity reported 46 MiB current texture memory. Warm Editor additive opens took 18–37 ms. GPU time is a recent sample per view, not utilization. Draw and triangle counts are UnityStats totals, including other passes. The first entrance pass reported 481 draws before small-prop shadow removal and mesh optimization. FPS varied between runs. Test a standalone build on the target hardware before release.

A 0.25 m grid sampled with a 0.26 m radius capsule from the street reached the garden, cyber aisle, kitchen, WC, three shops and stair foot after widening the lane. A temporary CharacterController continued from (17.28, 0.06, 14.45) to (16.92, 12.29, 5.72). Grid reachability is a clearance check and does not model every step or camera angle.

## Integration and review

1. Check out feature/environment, run `git lfs pull` and open the project in Unity 6000.7.1f1. Select **Warsha → Open neighborhood preview**, then **Warsha → Validate neighborhood preview**. No scene generation or package installation is required.
2. Enter Play Mode. Walk left from spawn into the garden. Follow the wall behind the terrace past the planter, turn right and pass the annex to reach the shops. Turn into the narrow stair entrance just past the grocer. Walk up to the far landing, turn around and climb the return flight. Leave the roof by the same stairs.
3. Use T to cycle the existing clock with the phone closed. Inspect the café, cyber aisle, market and roof. Check PC interactions on both sides and listen to the air conditioner, oven and rooftop wind. Existing PC controls and table prompts remain owned by gameplay.
4. For a future integrated player, include Assets/Warsha/Scenes/Environment.unity after Assets/Ahwa2006.unity in the build scene list. The current ExportWindows.Make explicitly exports only the reference scene. The gameplay owner should request `SceneManager.LoadSceneAsync("Environment", LoadSceneMode.Additive)` once after loading the reference, keep Ahwa2006 active and unload the overlay before replacing the session. Do not instantiate its root objects a second time.
5. Keep anchor transforms in local prefab space. Anchor_Monitor is the display centre and Anchor_MonitorCamera faces it along local +Z. Standalone CyberStation includes a CRT child. The ten instances disable that child to avoid overlapping the original display. Environment audio uses its own scene-bound sources and reads NeighborhoodAudio.Level. Registering them with the original persistent voice list would leave stale references on unload.

The saved scene contains 67 roots. Validation checks meshes, materials, audio clips, missing scripts, forbidden camera/listener/controller duplicates and six anchors on each of ten stations. A Play Mode unload/reload retained one camera and the active reference scene. Ambient sources went from three to zero and back. Garden views were inspected at 05:24, 08:00, 15:30, 17:51, 18:24 and 21:00.

### Review limits

This is an additive art pass. The existing café shell, table layout, cyber room base, shutters, trees and actor poses still supply much of the scene. The overlay alone has no base pavement, camera, avatar or game session. Quarter.Build is an authoring utility that recreates the overlay from the active reference and overwrites its generated prefabs. Make changes in source or preserve a separate copy before rebuilding.

Remaining art work includes more distinct furniture, the cyber snack and repair area, better pedestrian gait, a mounted delivery rider, dust, shisha smoke, leaf and cable movement and TV animation. The market lane is reached through the garden. There is no new opening through the original cyber wall or second roof exit. Existing wall foliage and the spawn overlap remain visible. No bake, occlusion data, dedicated LOD meshes, multiplayer integration, standalone performance run or target GPU validation is included. Check the mix by ear before release.
