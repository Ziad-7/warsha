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
8. Connect market stairs to a secluded residential roof. A temporary controller with player dimensions climbed both flights to Y 12.29 and cleared the landing. Checked the tank, laundry, street and pyramid views. The overlay trims foliage at the stair wall.
9. Animate local market routines, delivery bike, cat, birds and steam. Observed the bakery approach from Z 14 to 12.96 and inspected the seller and cat. The follow-up uses independently skinned decorative figures and local walk cycles without gameplay collision or shared state.
10. Follow the shared clock and add spatial loops. Night views checked at frame 425. Four original mono loops use linear falloff and the Environment volume. Gain and near–far metres are RoofWind 0.32 2–11, OvenFan 0.29 1–6, Cooler 0.16 1–5 and Compressor 0.25 1–6. Shader pools approximate local light with a baked lighting grid and the original clock.
11. Profile five views and widen the rooftop approach. All eight ground probes passed. Verified both stair flights from the lane and inspected all five renders. Target hardware confirmation remains open.
12. Add preview validation and integration instructions. Runtime unload and reload passed with one camera and ten stations. Draft review only. See the Windows tests below.

## Final Editor performance sample

Ryzen 7 5800H, RTX 3060 Laptop, 16 GB. Use Warsha → Profile environment in Play Mode with both scenes loaded. The camera draws to a 1920 × 1080 render texture. Each position warms up for 60 frames and samples 150 uncapped frames. The CSV and PNGs go to Logs. These short Editor runs include editor overhead and exclude presentation costs. They cannot certify sustained 60 FPS on a GTX 1660 SUPER.

| View | FPS | p95 ms | Draw calls | Triangles | Process CPU % | GPU frame ms | GC0 |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Entrance | 233.4 | 5.25 | 479 | 1,866,397 | 17.6 | 1.25 | 0 |
| Garden | 262.1 | 4.56 | 98 | 683,185 | 14.3 | 0.82 | 0 |
| Cyber | 213.3 | 6.03 | 213 | 835,382 | 15.8 | 1.09 | 0 |
| Market | 142.8 | 10.31 | 380 | 1,677,274 | 12.5 | 1.29 | 0 |
| Roof | 219.2 | 6.19 | 307 | 1,644,434 | 14.6 | 1.37 | 0 |

Unity reported 43 MiB current texture memory. Warm Editor additive opens took 18–37 ms. GPU time is a recent sample per view, not utilization. Draw and triangle counts are UnityStats totals, including other passes. FPS varied between runs. Test a standalone build on the target hardware before release.

A 0.25 m grid sampled with a 0.26 m radius capsule from the street reached the garden, cyber aisle, kitchen, WC, three shops and stair foot after widening the lane. A temporary CharacterController continued from (17.28, 0.06, 14.45) to (16.92, 12.29, 5.72). Grid reachability is a clearance check and does not model every step or camera angle.

## Integration and review

1. Check out feature/environment, run `git lfs pull` and open the project in Unity 6000.7.1f1. Select **Warsha → Open neighborhood preview**, then **Warsha → Validate neighborhood preview**. No scene generation or package installation is required.
2. Enter Play Mode. Walk left from spawn into the garden. Follow the wall behind the terrace past the planter, turn right and pass the annex to reach the shops. Turn into the narrow stair entrance just past the grocer. Walk up to the far landing, turn around and climb the return flight. Leave the roof by the same stairs.
3. Use T to cycle the existing clock with the phone closed. Inspect the café, cyber aisle, market and roof. Check PC interactions on both sides and listen to the air conditioner, oven and rooftop wind. Existing PC controls and table prompts remain owned by gameplay.
4. For a future integrated player, include Assets/Warsha/Scenes/Environment.unity after Assets/Ahwa2006.unity in the build scene list. The current ExportWindows.Make explicitly exports only the reference scene. In a custom build without the preview define, request `SceneManager.LoadSceneAsync("Environment", LoadSceneMode.Additive)` once after loading the reference, keep Ahwa2006 active and unload the overlay before replacing the session. Do not instantiate its root objects a second time.
5. Keep anchor transforms in local prefab space. Anchor_Monitor is the display centre and Anchor_MonitorCamera faces it along local +Z. Standalone CyberStation includes a CRT child. The ten instances disable that child to avoid overlapping the original display. Environment audio uses its own scene-bound sources and reads NeighborhoodAudio.Level. Registering them with the original persistent voice list would leave stale references on unload.

The saved scene contains 105 roots. Validation checks meshes, materials, audio clips, missing scripts, forbidden camera/listener/controller duplicates and six anchors on each of ten stations. A Play Mode unload/reload retained one camera and the active reference scene. The final reload retained four local audio sources, restored the original café collider on unload and reopened both routes. Garden views were inspected at 05:24, 08:00, 15:30, 17:51, 18:24 and 21:00.

### Follow-up review

- From inside the café, pass the right end of the counter and go between the calendar and the fridge. Turn slightly right inside the bakery to exit the market. A controller probe traversed the opening from Z 6.5 to 13.85. ReferenceOverlay replaces only the stucco mesh and its collider in memory, using an opening generated from the reference mesh. The test confirmed restoration on unload. The overlay also swaps the tree canopy material for its wind variant. Keep the base scene loaded first.
- From the garden exit turn left along the wall. The sofa and newspaper reader mark a quiet corner. Continue west past the end of the brick partition at Z 15.52 for a furnished flat and a tyre workshop. A controller probe reached both interiors. The rooftop staircase remains east of the grocer.
- The entrance to the cyber room has a snack shelf, cold drinks, clock and computer repair bench. Existing computer prompts remain unchanged. The new articulated market residents, cat, birds and delivery bike are decorative. They do not exchange game state or handle interactions.
- Lighting uses a 64 × 16 × 36 metre grid with one sample per metre. Quarter.BakeProbes samples five sky directions and tests line of sight to local warm and cool sources. LaneLight samples the baked texture and reads _AhwaNight. This is custom probe lighting. It requires no Unity lightmap or project-wide lighting changes. Fine details use instanced materials and static batching flags. Separate LOD groups cull distant decorative people. No project-wide occlusion bake was added.
- Screens, swaying cables and leaves, translucent shisha smoke, dust, fans and subtle sign and tube changes run locally. Atmospheric motion is decorative and may differ across clients.

### Windows preview

Use **Warsha → Build Windows neighborhood preview** from Edit Mode. The build includes both scenes and defines WARSHA_NEIGHBORHOOD only for that player. NeighborhoodPlayer loads the overlay once after Ahwa2006 starts. The existing build command and Editor build list are unchanged. Keep the entire ignored BuildNeighborhood folder together. To rerun the scripted visit from a PowerShell prompt in that folder, use `./Warsha.exe -screen-fullscreen 0 -screen-width 1920 -screen-height 1080 -checkVisit -logFile Visit.log`. The test writes captures, including Warsha_Data/Tour.wav, and exits automatically.

### Authoring boundaries

Use the saved Environment scene for review. Quarter.Build regenerates the overlay from the active reference and overwrites generated assets. Edit the authoring source or save a separate copy first. The overlay supplies no camera, pavement, avatar, gameplay clock or shared network session. The reference pedestrian can still visually overlap the player. Restart Play Mode after recompiling scripts because the base Cafe component loses transient state on a hot reload. No gameplay files were changed.

### Windows validation

The visible standalone player loaded 105 overlay roots in 46.3 ms. The five-second 1920 × 1080 entrance sample averaged 59.90 FPS at a 60 FPS cap with 16.82 ms p95. Inspected the visible run’s screenshots. Its scripted walk turned down the pavement and missed the table because the test uses the live camera heading. Both background runs passed the table check. The final background run exited 0 with WARSHA CHECK PASS, including 23 ambient sources, live audio, ten PC stations, phone invitation and reply, walking, tea billing, 100 domino rounds and both arcade games. Hidden runs cannot take screenshots. The recorded listening tour covered the café, cyber room, garden and street. It did not isolate each new emitter.

Unity warned that 126 reference collision meshes rely on automatic collision pre-baking. Coordinate importer changes with the reference owner before a future engine upgrade. Only the installed RTX 3060 laptop was tested. Sustained performance on the specified desktop GPU remains unverified.
