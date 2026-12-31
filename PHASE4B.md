# Warsha · Phase 4B

## Starting point

Local branch `feature/phase4-multiplayer` starts from the approved `48b9d63cff5b4289a4505044cae3237a93ac6d8e`. The older handoff SHAs were superseded by the integrated main branch. Fetched Git LFS content and checked both additive scenes, cast resources, RoomWire, the Party scripts, the three Phase 3 fixes and PartyBuild. The second machine was outside this test. Keep its art and character edits on 4A.

## Build on Windows

1. Use an authorized private clone containing these **local** checkpoints. A fresh clone of origin alone lacks 4B until the owner shares the commits. Install Git LFS, run `git lfs install`, `git lfs pull`, `git lfs fsck` and `python Tools/check.py` at the root.
2. Install Unity 6000.7.1f1 with Windows Mono support in Unity Hub. Add the root folder. Let Package Manager restore the manifest and lockfile, including Multiplayer Services 2.6.0 and Transport 6.7.0. No private keys or service account files are needed.
3. The public project link is stored in ProjectSettings. Confirm **Project Settings → Services** points at the existing **warsha** project ending in `0211`. For a different authorized project, link it via Hub or Services, then confirm anonymous Authentication, Lobby and Relay access in Unity Cloud. Use the same project and default environment on both builds. Do not paste tokens into the player, repo or logs. No billing changes are part of this setup.
4. Open Ahwa2006 for Editor play. Use **Warsha → Build integrated Windows game**. Alternatively, close the Editor and run the following in PowerShell at the project root. Wait for each export to exit before starting another.

```powershell
$unity = 'C:\Program Files\Unity\Hub\Editor\6000.7.1f1\Editor\Unity.exe'
& $unity -batchmode -nographics -quit -projectPath "$PWD" -executeMethod PartyBuild.Make -logFile "$PWD\integrated.log" | Out-Host
& $unity -batchmode -nographics -quit -projectPath "$PWD" -executeMethod Warsha.EnvironmentArt.NeighborhoodBuild.Make -phase4Preview -logFile "$PWD\preview.log" | Out-Host
```

Run `BuildPhase4B/Warsha.exe` with its entire folder intact. The preview flag redirects NeighborhoodBuild to BuildPhase4BPreview. The original preview menu still targets BuildNeighborhood. Keep generated builds private, including the existing cast resources. Ahwa2006 stays active. SceneGate queues pending callbacks for Environment and Gameplay. The preview defines WARSHA_NEIGHBORHOOD and omits Gameplay. No authored scene changes are required.

## Playtest

- **Multiplayer / Host or join** opens the room panel. Select Internet, character and a display name. Host a room and privately share its code. Join with that code on another machine. The host must stay connected. Leave via Esc → Room & voice. There is no migration. Lobby deletion on exit is best effort. On a crash the heartbeat stops. Use a new room if the old code expires.
- Private LAN accepts loopback or trusted RFC1918 IPv4. Enter the host address on the left and its code on the right. No forwarding. TCP 31761 is unencrypted and only used in LAN mode. For solo play choose Single player.
- Esc → Room & voice shows ping, ready, mute, individual gain, global gain, host kick, device and level meter. Enable the microphone explicitly, test it while the panel is open, then resume. **K** talks, **Left Alt** whispers, **L** shouts (switch to **T** in the panel). Automatic speech detection is optional. Ranges are 14, 2.8 and 30 metres. The microphone stops on focus loss, disconnect and call end. Calls use the same opt-in microphone and key settings.
- WASD moves, V toggles camera, J opens gestures, E sits, stands or uses a PC. Press 1 for tea, 2 for coffee, M for more choices, H to buy tea for a seated friend. F sips. X picks up or places a cup. R offers a drink to a seated partner with an empty place. Y accepts and N refuses. B settles the bill even after standing. Orders reserve cash immediately. Standing discards the cup and retains the bill. Esc → Room & voice → Wallet asks for or gives 1 LE. The starting wallet is Cafe.sessionCash, default 20 LE. Use I at a market counter for bread or at an interaction point to knock or inspect.
- P opens MISR 61. Use arrows and Enter to choose a contact, write, invite or call. Backspace returns. Y answers and N declines or hangs up. Calls take priority over other invitations. G challenges a seated partner. O spectates. Use Left/Right, Tab and Enter to play, R for rematch and E to leave the board.

## Services and trust

[Unity pricing](https://unity.com/products/gaming-services/pricing) lists the first 50 average monthly Relay CCU and 3 GiB per CCU up to 150 GiB/month free. Additional average CCU cost $0.16 each. Additional traffic is $0.09/GiB US/EU and $0.16/GiB Asia/Australia. Lobby bandwidth is listed as free with qualifications. Check the dashboard for current project usage, pricing and regional applicability before wider testing. Do not assume a hard spending cap.

We kept the existing host rules and selected [Unity Multiplayer Services](https://docs.unity.com/en-us/mps-sdk/players) with private Lobby and secure WebSocket Relay. This passed the transport handshake on this Windows setup where DTLS timed out. Relay adds a network hop and WebSocket retransmissions can delay speech. [Photon Fusion](https://www.photonengine.com/fusion/pricing) advertises 100 free CCU for the first game and a 200 CCU paid tier. It would add another provider, app identity and replication integration. Unity Vivox lists 5,000 free peak concurrent users and a paid tier starting at $2,000 per 5,000. It would add separate voice channel, identity and privacy integration. The current voice code keeps routing in the existing authority. It requires maintaining our own jitter buffer, codec and filtering.

[Anonymous Authentication](https://docs.unity.com/en-us/authentication/use-anon-sign-in) uses a local profile. Clearing the cache can lose an unlinked account. A per-session random ticket is checked against a digest on the authenticated Lobby player record. The host reserves a disconnected identity for 35 seconds after detecting loss. Reconnect is intended for temporary link loss within the same running process. Kicks block that identity for the room. This is a friends-only trust model. Unity handles authentication, membership and relayed traffic. The host processes gameplay, SMS and voice in clear form and can inspect them. Nearby peers are excluded from an active phone call. There is no end-to-end privacy from the host. No recording feature is included.

## 4A presentation interface

Read `Cafe.Actors` or subscribe to `Cafe.Presented`. ActorFrame carries a room-scoped integer actor ID, Unity world position in metres, world quaternion, local velocity in m/s, grounded flag, world look point, seat index (-1 free), anchor string, held drink and phone flag. Stable seat and computer keys are seat/0…11 and pc/1…10. Other environment keys combine authored marker type and centimetre coordinates. Moving a marker changes its key. Keep coordinates aligned across builds. Session actor IDs survive authenticated resume. Drop missing actors and reset cached sequences on room changes. On a first snapshot establish the baseline. Play a one-shot only when actionId increases. Actions include Gesture1…8 (wave, point, laugh, clap, greet, call over, celebrate, frustrated), Sip, Receive, Handoff, Pickup, Place, Knock, Inspect and Purchase. Intermediate events may coalesce between snapshots. PartyCheck consumes a seat frame. 4A can feed its own frames locally without a network session. Private missions have a server-only assignment hook and a local event, with no deduction mode.

## Verification and reproduction

The players were launched separately with unique working directories and log files. Use a fresh directory per process to isolate images. All commands below are arguments to Warsha.exe. These are developer tests for a trusted local environment.

| Check | Observations |
| --- | --- |
| Phase 3 integrated baseline | Built unmodified at the SHA above. Visit passed, market and roof PNGs written, two LAN processes passed. Raw 16 kHz mono PCM, 960 bytes per 30 ms, trusted private TCP only. No headset evidence. |
| Integrated `-checkVisit` | Exercises the actual forward walk, table reach, café order, ambient audio, NPC phone, arcade and 100 rounds. Automated heading is reset and live turn input suppressed. |
| Both exports `-marketCheck` | Renders Market.png and Roof.png. Integrated loads Gameplay plus Environment. Preview loads Environment. One camera and listener observed, Ahwa2006 active. 30 mapped world interactions, ten PCs. No fixed root count. |
| Integrated `-partyCheck -leader`, then `-partyCheck` | Two loopback processes. Wrong code rejected, seats contested, SMS, private synthetic voice, tea, handoff, sip, dominoes and rematch passed. Last ping sample 50 ms on both. |
| Integrated `-authorityCheck` | In-memory server with up to 12 identities, no network. Version mismatch, simultaneous chair, late join, call and SMS bystander exclusion, spectator view, refused handoff, purchase recovery, bill on stand, duplicate gift, bread, cash floor, 10 simultaneous PC reservations, conflict, capacity and kick passed. A synthetic sender omitted two of ten voice frames at 50 ms intervals. This tests delivery logic, not a full network impairment simulation. |
| Integrated real Relay, one PC | Two Windows processes with different anonymous profiles used the hosted Unity services. Private join by code, membership validation, seat conflict, SMS, call routing, order, forced guest transport disconnect, authenticated resume with the same ID, seat and drink, handoff, sip, private hands, domino round, rematch and cleanup passed. Reusing the same code after shutdown returned JoinCodeNotFound. Last guest application ping 233 ms. The 16 ms host sample measures local processing. These are single samples, not an audio latency benchmark. |

For automated Relay testing set WARSHA_CHECK_FILE to the same **new absolute temporary file path** in both processes. Launch the integrated host with `-partyCheck -relayCheck -leader`. When it writes the code, launch the guest with `-partyCheck -relayCheck -cloudGuest`. Delete the temporary file on completion. Only share the code privately. The preview is intended for neighborhood review. Use the integrated player for acceptance even though both share runtime scripts.

### Limits and failures

- Initial DTLS attempts never established transport here. WSS succeeded. An early guest timeout recovered with a 634 ms final guest ping. A previous cleanup test printed a pass after a failed assertion. The runner now throws and exits on failure. A separate forced-reconnect run exposed queued moves arriving before player restoration. The client now waits for the welcome packet and the test requires a fresh actor snapshot before continuing.
- A synthetic sine block measured 0.0107 maximum absolute sample error. Each 30 ms block is 480 companded bytes, 493 bytes including the Relay application header (~131.5 kbit/s per continuously active recipient before transport overhead). The equivalent LAN JSON test frame was 935 bytes plus newline. LAN voice uses the legacy TCP stream. A bounded playback queue buffers two frames. Occlusion ray probes returned blocked at café/cyber, furnished flat and rooftop above street, clear at bakery doorway and tyre workshop. These observations concern geometry only.
- Hidden player ScreenCapture screenshots were unavailable. Explicit market and roof renders worked. Unity warns about inherited collision pre-baking on 126 meshes. No authoring changes were made to address that warning.
- Pending acceptance requires two separate home networks and real headsets. Check both directions at the five locations, step across each audible range and zoom the camera. Confirm the meter, whisper, shout, automatic speech, mute and gain. Hang up, defocus and disconnect while checking that transmission stops. Include a third listener outside the call and verify no call leakage. Repeat the café order, gift, handoff and full round. Record numerical results only. No conversations were recorded. Twelve real clients, extended loss or congestion, host failure during a match, actual microphone quality and measured mouth-to-ear latency remain unverified.

