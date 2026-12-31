# Phase 3A • friends test

> This is the historical LAN test. Use [Phase 4B](PHASE4B.md) for current Internet and LAN setup and [Phase 4A](PHASE4A.md) for presentation details.

Use the same Windows build on both computers. The earlier Phase 2 executable cannot join these sessions.

1. Run Play-Multiplayer.cmd or BuildPhase4B/Warsha.exe. Select **Multiplayer / Host or join** at the bottom. Select a portrait.
2. Host one room. The eight-character code appears at top left. Give your friend the code and the host's private IPv4 address. Use ipconfig to identify the active LAN or private VPN adapter. 127.0.0.1 works for a second window on the same PC.
3. The guest enters the address and code and selects **Join room**. If Windows asks, allow this application on the trusted private network only. The host listens on TCP 31761. Never forward the port to the internet. Use an existing private VPN for different networks.
4. Use Esc → Room & voice for the roster, per-player mute, volume, microphone device, opt-in microphone, automatic voice, silent handset and leaving. Microphone starts off. K talks, Left Alt whispers, and auto voice is optional. The host leaving ends the session. An online menu does not pause other players.
5. P opens MISR 61. Open Contacts, choose a player, then select a preset or Write SMS. Scroll down to option 7 to call. Y accepts an incoming call or game invitation. N declines or hangs up. Close the phone before responding. Microphones turn off after a call. Live messages are kept in memory only.
6. Walk straight ahead from spawn and sit opposite each other at the same table using E. The table near the front left has a pair of seats. H buys the other player a tea. Order separately with M. F sips. B settles a bill. G challenges the other sitter. Y accepts. Use arrows, Tab and Enter to play, Space to pass, R on both machines for a rematch. O watches a nearby game. E leaves a game, then E stands.
7. Hold J and click a gesture. T advances time on the host.

## Trust and limitations

Local prototype for 2–12 participants. Only two instances have been tested. The host routes targeted messages, audio and private hands. There is no end-to-end encryption or authenticated account identity. Use only on trusted networks and with a trusted host. Don't enter sensitive data. The room code is ephemeral. No public relay, matchmaking, reconnection or host migration yet. TCP voice uses raw mono PCM. Audio packet routing can be tested without opening a microphone. Live sound quality still needs a two-headset session.

Player positions are client driven with host bounds checks. Host owns seats, drinks, bills, hands, calls and turn rules. The online drink queue uses timed deliveries, not animated service. Food, inventory trades, splitting bills, synchronized PC games and paired handshakes remain future work. Contacts use session numbers. The seven Meshy Lite portraits share the original clothing rig. They are adapted from DUST team figures under CC BY 4.0, with vertex colors, portrait fit and glasses retained. The approved game portraits and textures are included through Git LFS. See CREDITS.md for attribution.

## Environment integration

Leave Assets/Ahwa2006.unity untouched. Gameplay and Environment load additively with Ahwa2006 active. The integrated player uses InitParty. The separate WARSHA_NEIGHBORHOOD preview uses NeighborhoodPlayer instead. CafeAnchor on a transform supplies a stable ID and kind. Spawn 0 sets the base spawn. SeatPoint IDs 0–11 override the corresponding fallback seats in Seats.json. Assign the cup child transform and orient the seat toward the table. Both players need the same environment. Pair seats with cup anchors less than 0.95 m apart. TablePoint, ComputerStation, DoorInteraction, OrderPoint and ActivityPoint mark future integration points. Gameplay anchors are discovered when Gameplay is ready. Keep network seat and spawn anchors in that scene. Keep the folder GUIDs for your own scene when merging work.

## Build and reproduce

With Unity 6000.7.1f1 and Windows support, close the editor and run from the repository root in PowerShell. Substitute your editor path if needed.

```powershell
& "X:\Unity\Editors\6000.7.1f1\Editor\Unity.exe" -batchmode -nographics -quit -projectPath "$PWD" -executeMethod PartyBuild.Make -logFile "$PWD/Logs/Party.log"
```

Start one executable with -partyCheck -leader and another with -partyCheck within ten seconds. Use different -logFile destinations and windowed mode. These automated checks bind loopback only. Both logs should end with SESSION PASS before teardown. Use -checkVisit separately to run the offline regression.
