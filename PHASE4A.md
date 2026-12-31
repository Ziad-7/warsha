# Warsha • July 2006 art pass

Branch `feature/phase4-art` starts at `48b9d63cff5b4289a4505044cae3237a93ac6d8e`. Unity 6000.7.1f1. The art pass retains Ahwa2006, Gameplay and Environment in the integrated scene order. Includes Phase 4B main 510344b. The art adapter consumes Cafe.Actors. Phase 4B owns transport, voice, game rules and the Multiplayer Services packages.

## Play

Run `BuildPhase4A/Warsha.exe` with its data folder intact. For a fresh clone run Git LFS pull and use **Warsha → Art review → Build Phase 4A**. The previous launchers still target their own builds. Add `-classicRig` to compare the prior portrait rig and HUD.

Enter starts solo. Use Multiplayer to cycle through the seven portraits. WASD walks, Shift runs, V switches camera, E sits or stands, 1 orders tea, F sips, G starts dominoes, P opens the phone, J plus a click picks a gesture, T changes time and Esc pauses. See PLAY.md and MULTIPLAYER.md for all bindings and LAN limitations.

Look for the ceramic sugar bowl and dated Arabic newspaper on the checked table on the right as you walk into the café. Continue through the bread sign at the back. The grocer and roof stairs are east. From the garden head west behind the brick divider to the furnished flat and the tyre shop. The workshop is decorative. No new transaction or inventory rules have been added.

## Presentation contract for 4B

Use `PortraitRig.Apply(JulyPose pose, float dt)` once per visible actor per frame in LateUpdate. JulyStage uses the Phase 4B ActorFrame snapshots and smooths motion via the current interpolated visual transforms. The adapter establishes an initial actionId baseline per remote actor, ignores repeated snapshots and maps Gesture1–8, Sip, Handoff, Receive, Pickup, Place, Purchase, Inspect and Knock to the local action sequence. It uses local controls offline. Do not run both presentation drivers on one actor. These are renderer inputs, not a wire protocol.

| Field | Meaning |
| --- | --- |
| actorId | Stable integer for a session participant. Zero is reserved by the local adapter. Changing it resets clocks and actions. |
| seatId | Negative while standing. Otherwise the stable seat anchor ID. Supply the seat transform as the pose when seated. |
| position, rotation | World metres and Unity quaternion at the feet or seat origin. The imported body faces local minus Z. |
| localVelocity, grounded | Metres per second in the body frame and controller ground contact. Walk stride uses horizontal speed. |
| lookTarget | Nullable world point in metres. The head turns within a limited angle. |
| held, phoneOpen, calling | Empty, Tea, Coffee or Phone. The phone takes precedence. The current cup is shared by both beverages. The adapter knows the local call and remote phone-open flag. |
| action, sequence | None, Wave, Point, Laugh, Clap, Greet, Beckon, Celebrate, Frustrated, Sip, Domino, Handoff. Increment an unsigned sequence per actor for each new action, including None to interrupt. Zero is idle. Older or duplicate sequences are ignored. |
| dt | Seconds since the last presentation update. Zero freezes the rig. |

Construct a rig from the dressed standing template after applying the correct portrait. Dispose and re-create on outfit changes. Call Reset on reconnect or ID reuse before the next pose. Dispose when an actor leaves. Mesh and bone names stay inside presentation. Phase 4B controls ownership. The receiving and offering poses are illustrative reaches, with no exact finger-to-finger alignment. Remote ground, look, held drink, sip and phone markers come from ActorFrame. Private calls share the public phone pose. Local domino movement is triggered by Enter. Remote domino selection is not exposed. The rig uses procedural movement and weighted joints. It has no facial blendshapes or terrain foot IK.

## Authoring and review

`Assets/Warsha/Presentation/Editor/July.cs` creates separate W4 prefabs below the July 2006 root. **Warsha → Art review → Rebuild July props** replaces just this group. Quarter.DetailPass calls the same authoring function during full regeneration. Use a disposable copy for a full Quarter.Build because it recreates the entire overlay. Keep the active café open when regenerating. Existing probe texture, LaneLight, the sun clock, gameplay anchors and collision meshes are preserved in the working project. The PNG signs are shipped. Tools/PrintShop.ps1 rebuilds the original typography on Windows with Traditional Arabic installed.

For a clean test directory launch the executable with `-screen-fullscreen 0 -screen-width 1280 -screen-height 720 -logFile <absolute path>` and the switches below. Keep working directories separate.

- `-artProof` records the fixed daylight and evening views, a capped 180-frame sample and the controller route.
- `-artProof -route` runs the route only. It plans a floor path and moves the actual controller. The controller is reset to spawn between the west walk and the bakery route.
- `-artProof -poses` captures the seven portraits and interrupts a point with a handoff. Add `-prototype` for Ziad alone.
- `-wardrobe` captures the real menu, skin selection, handset, street and table.
- `-checkVisit` runs the offline regression. For the LAN test launch `-partyCheck -leader` and a second `-partyCheck` process within ten seconds. The automated voice packet uses silence.

## Integrated verification

Tested with the merged Phase 4B code on a GTX 1660 SUPER. The Phase 4A review export and the standard Phase 4B integrated export include the same gameplay and presentation. BuildPhase4BPreview is a separate two-scene viewer.

- Compared 20 matched images across 10 camera locations. At 1280 × 720 with a 60 FPS cap, the 180-frame entrance sample measured median 16.67 ms both before and after. The 95th percentile moved from 17.09 to 17.10 ms. This fixed-camera sample hides the avatar. A separate live player sample measured 16.67 ms median and 17.08 ms p95. These short capped samples do not measure headroom or crowded sessions.
- Checked all seven standing and seated portraits, profile and rear angles, walking, running, sipping, phone and gestures. Gomaa and Seif retained the face textures. Reimporting the six additional GLBs outside the repository reproduced the approved files byte for byte. Ziad matched the recorded source hash.
- Both player exports kept Ahwa2006 active with one camera and one listener, loaded the environment once and found 30 interactions including 10 stations. Only the integrated export loaded Gameplay. In a disposable copy before the 4B merge, full Quarter regeneration and preview validation passed with 23 new prop instances.
- Two controller walks from spawn passed. The first reached the garden, flat and workshop. The second traversed the bakery and market, climbed both stair flights to Y 12.29 m, then descended to street level. No new colliders were added.
- The offline test passed including NPC phone, tea service, stations, 100 domino rounds and arcade checks. Simulated authority checks passed with 12 identities. Two-process LAN and hosted Relay checks passed, including SMS, synthetic voice routing, drink handoff, sip and rematch. Relay also restored identity, seat and drink after forced loss.
- Voice uses the actor head at 1.55 m standing and 1.13 m seated, separate from the camera listener. Acoustic probes found the café wall, apartment wall and roof obstructed, with the bakery opening and workshop clear. Live headsets, different internet connections, a crowded live room and long-session performance remain unverified.
- This pass retains existing market routines, courier, fans, foliage, CRTs, smoke and probe lighting. Changes concentrate on the café, west lane and cyber booths. The art layer leaves server and transport code unchanged. The previous segmented rig is available with -classicRig.
