# Assignment 3 — Networked Multiplayer FPS

This project is a Photon PUN 2 multiplayer first-person shooter developed for ECE3200 Assignment 3. It implements all six items in the assignment brief (7 marks total) and extends the tutorial project with multiple maps, a menu, networked audio, explosive projectiles, chat, improved weapon presentation, and upgraded environments.

## Project Information

- Unity version: **2022.3.43f1c1**
- Render pipeline: **Built-in Render Pipeline**
- Networking: **Photon PUN 2**
- UI: **Unity UI and TextMesh Pro**
- Main build scenes:
  1. `Assets/Scenes/Menu.unity`
  2. `Assets/Scenes/Inside.unity`
  3. `Assets/Scenes/Outside.unity`

## Assessment Requirements

The marking criteria below are taken from `Assignment 3/BasicRequirements.md`.

| Requirement | Marks | Implementation and evidence |
|---|---:|---|
| Photon PUN callbacks and successful multiplayer room joining | 1 | `RoomList` connects with `PhotonNetwork.ConnectUsingSettings()`, joins the lobby in `OnConnectedToMaster()`, and receives live room-list updates. `RoomManager` uses `JoinOrCreateRoom()` and spawns the network player from `OnJoinedRoom()`. |
| Player movement, including walking and jumping | 2 | `Movement` implements Rigidbody-based walking, sprinting, jumping, ground detection, velocity limiting, and air control. Only the locally owned player has movement and its first-person camera enabled. |
| Gunplay and Photon health system | 1 | `Weapon` performs camera-based hit detection and sends `TakeDamage` through Photon RPC. `Health` updates the health bar/text, destroys the defeated network player, records the death, and respawns the local player. |
| Weapon recoil | 1 | Each weapon has a fire animation that provides visible firing recoil and recovery. The project also includes mouse-driven weapon sway for additional first-person motion. |
| Weapon-system synchronization using RPC | 1 | Damage is synchronized with `TakeDamage`; selected third-person weapons are synchronized with buffered `SetTPWeapon`; nicknames, gunshots, footsteps, chat messages, scores, kills, and deaths are also shared between clients. |
| Weapon-switching system | 1 | `WeaponSwitcher` supports number-key and mouse-wheel selection. Switching plays the old weapon's holster sequence, activates the selected weapon, plays its draw sequence, refreshes the ammo UI, and broadcasts the third-person weapon index. |
| **Total** | **7** | All required categories are represented in the current project. |

## Main Improvements Beyond the Basic Requirements

### Menu and Multiple Maps

The project starts from a separate menu scene and allows the player to choose between two multiplayer environments:

- **Inside** — a cold-night warehouse/hangar environment.
- **Outside** — a larger outdoor industrial environment.

Both gameplay scenes contain their own lobby UI, room manager, spawn points, cameras, lighting, and environment configuration.

### Lobby and Room Browser

- Create or join named Photon rooms.
- Display available rooms and current player counts in a dynamic ScrollView.
- Select a generated room entry to pass its room name into the join flow.
- A ten-second lobby countdown temporarily disables room creation and generated room-entry buttons while the room list is being populated.
- A connecting screen provides feedback while entering the selected room.

### Expanded Weapon System

The player has multiple weapon types, including rifles, a shotgun, and a projectile launcher.

- Per-weapon ammo and magazine values.
- Reload locking and ammo UI refresh.
- Draw, holster, fire, and reload animation sequences.
- Muzzle flashes and network-instantiated impact effects.
- Shotgun pellet count and configurable spread.
- Separate first-person and third-person weapon hierarchies.
- A dedicated Weapon Camera keeps first-person weapons visible near level geometry.

### Explosive Projectile Weapon

The launcher creates a Photon network projectile with Rigidbody synchronization. On collision, the projectile creates a synchronized explosion effect, applies area damage, and is network-destroyed.

The area-damage implementation deduplicates targets by their `Health` component, preventing a player with multiple colliders from receiving the same explosion damage more than once.

### Multiplayer Audio

`PlayerPhotonSoundManager` broadcasts weapon and footstep sounds with RPC so that other clients can hear them. Footstep playback includes small randomized pitch and volume variations.

The weapon animation system also supports frame-accurate local action sounds through `Weapon.PlayActionSound(int)`, allowing reload, draw, holster, magazine, bolt, and pump sounds to be attached to Animation Events.

### Multiplayer Chat

- Press **Y** to focus the chat input.
- Press **Enter** to send a message to all players through Photon RPC.
- Press **Escape** to leave chat input mode.
- Movement and weapon input are suppressed while the chat field is active.

### Player Feedback and Match Information

- Player nickname entry and synchronized world-space name labels.
- Health text and a health bar.
- Ammo and magazine UI.
- Randomized spawn-point selection.
- Automatic local respawn after death.
- A scoreboard sorted by score, with nickname, score, kills, and deaths.
- Network-synchronized gunshots and footsteps.

### Environment and Presentation

- Two visually distinct environments rather than the original tutorial test level.
- HDR sky/environment materials, fog, reflection settings, and scene-specific lighting.
- Indoor cold-light presentation for the hangar and a brighter outdoor industrial map.
- Weapon sway, animation-driven recoil, muzzle flashes, impact particles, and explosion effects.

## Controls

| Input | Action |
|---|---|
| `W`, `A`, `S`, `D` | Move |
| Mouse | Look around |
| Left Shift | Sprint |
| Space | Jump |
| Left Mouse Button | Fire |
| `R` | Reload |
| `1`–`9` | Select a weapon by hierarchy index |
| Mouse Wheel | Cycle weapons |
| `Tab` | Hold to display the scoreboard |
| `Y` | Focus chat input |
| `Enter` | Send chat message |
| `Escape` | Exit chat input mode |

## How to Run

1. Open the project with **Unity 2022.3.43f1c1**.
2. Confirm that a valid Photon App ID is configured in Photon Server Settings.
3. Open `Assets/Scenes/Menu.unity`, or run the build from its first scene.
4. Select the **Inside** or **Outside** map.
5. Enter a nickname.
6. Create a room, or select an existing room from the room list.
7. Use two clients to verify multiplayer behaviour. A convenient setup is one Unity Editor client plus one standalone build.

Both clients must use the same Photon App ID, App Version, region, and selected gameplay scene.

## Suggested Marking Test

1. Start two clients and choose the same map.
2. Client A creates a named room.
3. Client B selects that room from the dynamic room list.
4. Verify that both players spawn and can see each other's nicknames and movement.
5. Test walking, sprinting, jumping, and air control.
6. Fire at the other player and verify synchronized health reduction.
7. Observe visible firing recoil and weapon sway.
8. Switch weapons with a number key and the mouse wheel; verify that the remote third-person weapon changes.
9. Verify gunshot and footstep audio on the other client.
10. Test the shotgun spread and explosive launcher.
11. Hold `Tab` to verify synchronized score, kills, and deaths.
12. Press `Y`, send a chat message, and confirm that both clients receive it.

## Important Scripts

| Script | Responsibility |
|---|---|
| [`RoomList.cs`](Assets/RoomList.cs) | Photon connection, lobby entry, cached room list, and dynamic room UI |
| [`RoomManager.cs`](Assets/RoomManager.cs) | Room join/create request, network player spawning, and player statistics |
| [`PlayerSetup.cs`](Assets/PlayerSetup.cs) | Local-player activation, nickname RPC, and third-person weapon RPC |
| [`Movement.cs`](Assets/Movement.cs) | Walking, sprinting, jumping, air control, and movement animation selection |
| [`Weapon.cs`](Assets/Weapon.cs) | Hitscan/projectile firing, ammo, animation sequences, effects, recoil presentation, and action sounds |
| [`WeaponSwitcher.cs`](Assets/WeaponSwitcher.cs) | Local weapon selection and synchronized third-person weapon state |
| [`Health.cs`](Assets/Health.cs) | Network damage, health UI, death, statistics, and respawn |
| [`Explosive.cs`](Assets/Explosive.cs) | Projectile collision, synchronized explosion, deduplicated area damage, and network cleanup |
| [`PlayerPhotonSoundManager.cs`](Assets/PlayerPhotonSoundManager.cs) | RPC-synchronized footsteps and gunshots |
| [`Gamechat.cs`](Assets/Gamechat.cs) | In-room Photon chat and input-mode control |
| [`LoadBoard.cs`](Assets/LoadBoard.cs) | Scoreboard sorting and score/KD display |
| [`MenuSceneNavigator.cs`](Assets/MenuSceneNavigator.cs) | Menu navigation to the two gameplay scenes |
| [`LobbyReadyGate.cs`](Assets/LobbyReadyGate.cs) | Lobby countdown and temporary button locking |

## Key Prefabs and Scenes

- `Assets/Resources/Player.prefab` — network player, local camera, UI, weapons, PhotonView, health, and audio.
- `Assets/Resources/Launcher Bullet.prefab` — synchronized explosive projectile.
- `Assets/Resources/Explosion13.prefab` — explosion particle and audio effect.
- `Assets/Resources/Room Item.prefab` — dynamically generated room-list button.
- `Assets/Scenes/Menu.unity` — map selection menu.
- `Assets/Scenes/Inside.unity` — indoor cold-night hangar multiplayer scene.
- `Assets/Scenes/Outside.unity` — outdoor industrial multiplayer scene.

## Third-Party Packages and Assets

The project uses Photon PUN 2, TextMesh Pro, Unity Post Processing, FPS Warehouse environment content, industrial FPS environment content, Hovl Studio explosion effects, KriptoFX muzzle flashes, and additional UI/audio/model assets included under `Assets`.

These third-party resources support presentation and content production; the gameplay integration, Photon room flow, player/weapon logic, synchronization, UI wiring, scene setup, and project-specific fixes are implemented in this Unity project.

## Notes

- Multiplayer testing requires an internet connection to Photon services.
- Room-list updates are asynchronous; the lobby countdown prevents immediate interaction while the list is initially populating.
- The initial weapon is activated directly at spawn. Draw audio/animation is most easily tested by switching to another weapon and then switching back.
- Large imported environment assets may require Git LFS or selective asset cleanup when submitting through GitHub.


