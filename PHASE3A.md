# Phase 3A • private sessions

Base 5011a3c. Work stays on feature/multiplayer. Preserve Ahwa2006 and the Phase 2 build.

1. Local host and client with secret join code, capacity, connection timeout and cleanup. Test a wrong code and a disconnect.
2. Build seven DUST portrait variants on the existing player rig. Add a gameplay scene, spawn anchors and a host/join screen.
3. Replicate positions and gestures. Verify with independent players.
4. Add opt-in push to talk, targeted MISR messages, calls and mute. Never record voice or persist network chat.
5. Arbitrate seats, table groups, drink orders and domino hands on host. Exercise conflicting requests.
6. Build Windows players in BuildPhase3Integrated. Repeat a scripted two-process session. Verify offline mode and check main before handoff.

## Decision
Use a managed TCP host on a trusted LAN or private VPN for the first playable. No service keys or external matchmaking. Reliable ordering simplifies small table games. Head-of-line blocking makes this a poor long-term voice transport. The host is trusted. Do not expose this prototype on a public port. Session codes gate entry but do not encrypt traffic.

For internet play use Unity Multiplayer Services sessions with Relay for connectivity and Lobby for discovery. Netcode for GameObjects fits the existing GameObjects but requires an ownership and prefab migration. Mirror and FishNet also offer replication and transport options but still need a hosting/relay plan. Vivox is a candidate for spatial channels with managed voice instead of custom PCM. Cloud configuration and authentication are outside the local test.
References: https://docs.unity.com/en-us/mps-sdk • https://docs-multiplayer.unity3d.com/netcode/current/about/ • https://mirror-networking.gitbook.io/docs/ • https://fish-networking.gitbook.io/docs/ • https://docs.unity.com/ugs/en-us/manual/vivox-unity/manual/Unity/Unity


## Verification
Two Windows players on loopback tested entry, wrong-code rejection, exclusive seats, targeted SMS, a call handshake, silent PCM routing, a gifted drink, full domino round, rematch and client disconnect. Both session logs passed twice. The offline smoke run passed at 1280x720 with 59.61 FPS over the initial 5-second view at a 60 FPS cap. No sustained network performance claim. Unity Play Mode loaded Ahwa2006 and Gameplay together. The base scene was unchanged.

Read MULTIPLAYER.md for the private test and outstanding work. Run python Tools/package_party.py after the build to create the ZIP. The approved portraits are now included in the repository. Keep generated ZIPs out of Git.
