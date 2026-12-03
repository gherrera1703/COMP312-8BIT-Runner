# Testing procedure

Latest recorded session: [December 2, 2026 test results](TEST_RESULTS.md), including measured results, partial coverage, and remaining checks.

## Scope and setup

This is a repeatable manual acceptance procedure, not a claim that all cases passed on every platform. Record the exact commit (or local-change state), tester, device/OS, Unity/build version, level, class, and date.

Open the project with Unity 6000.6.0f1, wait for compilation, open Assets/Scenes/TitleScreen.unity, and press Play. Record new Console errors. Preserve existing saves; use a fresh test profile/device when testing first-time progression.

## Actions and expected results

| ID | Actions | Expected result |
| --- | --- | --- |
| 1 | Open title menus using mouse and keyboard; return from Level Select, Controls, and Sound. | Readable text, correct navigation, and a restored title menu. |
| 2 | Start separate runs with Ranger, Fighter, and Swordsman. | Character art, attack, and HUD match the choice. |
| 3 | Move with A/D or arrows, jump with Space, and attack with J. | Responsive movement, jumps, and class attacks. |
| 4 | Jump against each side of a wall while holding toward it. | The player falls instead of sticking; normal landing/jumping still works. |
| 5 | Try jumps just before landing and just after leaving an edge. | Small timing forgiveness works without repeated midair jumps. |
| 6 | Remain visibly separated from a melee enemy; jump clear; dodge during its warning. | No distant or vertically separated hit; leaving reach avoids the strike. |
| 7 | Put solid cover between characters; narrowly avoid a bullet, then take a direct hit. | Cover blocks attacks; a near miss is safe; direct contact damages the player. |
| 8 | Touch each level's hazard and stay briefly nearby. | It sits on its platform, its damage follows the visible shape, and invincibility prevents rapid repeated damage. |
| 9 | Fire ten normal Ranger shots, then keep trying during reload. | 20 damage per shot; five-second automatic reload before refilling. |
| 10 | Upgrade Ranger, including while reloading. | Faster shots, longer range, unlimited ammo, canceled reload, and stronger knockback than normal shots. |
| 11 | Punch with Fighter before and after upgrading. | 30 damage; upgraded punches are faster and have double knockback. |
| 12 | Slash with Swordsman before/after upgrading in both directions. | 30 damage and longer reach than Fighter; upgraded red crescents face correctly. Slash and wave do not double-hit one target from the same swing. |
| 13 | Defeat an enemy and walk/fire past its body. | Death animation finishes; the body remains, stops attacking, and does not block movement/shots. |
| 14 | Die before a checkpoint, then activate a checkpoint and die again. | Each death costs one life; respawn uses the start or latest checkpoint and restores health. |
| 15 | Fall while invincible and lose all lives. Retry the level. | Falls still kill; zero lives produces Game Over; retry restores the attempt. |
| 16 | Complete levels in order; replay a perfect clear with fewer coins. | Next-level unlocks work; earned perfect clears are retained. |
| 17 | Collect every coin AND finish each main level. | The Vault unlocks. Partial totals do not qualify. |
| 18 | Enter the final chamber and choose Restore. | The choice pauses gameplay; continuing gives 100 health/three lives and retains current abilities. |
| 19 | On another attempt choose Secret Level 3 with each class; then restart. | 50 health/one life; upgraded abilities; Ranger damage 60, Fighter/Swordsman 90; HUD identifies upgrade. Restart clears it. |
| 20 | Perform movement/combat/pickups/checkpoints/upgrades; change levels and use menus. | Appropriate effects and the correct level music play without duplicate audio managers. |
| 21 | Adjust both sound sliders, mute them, and restart. | Correct sound category responds and user settings persist. |
| 22 | Follow all first-level tutorial prompts; skip and replay from pause. | Lessons advance with actions; skip hides them; replay restarts them; later levels have no tutorial. |
| 23 | Build with TitleScreen first and all four playable scenes included. Extract the full distributed ZIP on the intended device. | Complete app/executable and runtime/data files are present; menus, audio, play, saves, retry, and Quit work outside Unity. Verify Mac executable permissions. |

## Complete playthroughs

For each combination, verify the finish is reachable, all coins are obtainable, checkpoints are safe, and melee classes can handle shooters. Leave Pending until a tester completes it.

| Course | Ranger | Fighter | Swordsman |
| --- | --- | --- | --- |
| First Steps | Pending | Pending | Pending |
| High Road | Pending | Pending | Pending |
| Sky Siege | Pending | Pending | Pending |
| The Vault | Pending | Pending | Pending |

## Development checks already performed

Targeted Editor checks during development covered compilation, menu callbacks, class damage values, Ranger knockback/reload behavior, wall friction, melee distance/dodging/cover, bullet near misses, tutorial progression, audio playback/muting/scene changes, and selected geometry/respawn checks. Recent combat/title checks passed on December 2, 2026. These temporary checks are not a maintained automated suite or proof of complete playthroughs on all devices.

## Record each session

- Tester and date:
- Commit / local-change state:
- OS/device and Unity/build version:
- Class and level:
- Test IDs run:
- Result for each: Pass / Fail / Not tested:
- Expected versus actual behavior and reproduction steps:
- Screenshot/log reference:
- Remaining issues:

