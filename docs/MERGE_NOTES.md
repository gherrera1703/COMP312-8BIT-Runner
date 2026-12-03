# Combined runner project

This branch combines the latest runner at `db2c740` with Shu's editable project supplied in `Archive.zip`. The original `feature/level-development` checkout remains unchanged. The combined project is on `merge/shu-implementations`.

## What was kept

- Current wall-friction fix, melee reach/windup/dodge/cover checks, smaller bullet hitboxes, reduced normal Ranger knockback, and stronger upgraded knockback.
- Ten-round Ranger magazines, five-second reload, unlimited upgraded ammo, red crescent shockwaves, impact art, sound/music, tutorial, and polished title screen.
- Three lives, start/checkpoint respawns, retained enemy corpses, connected platform supports, and the existing 45-coin secret course.
- Full-health/three-life versus half-health/one-life/triple-damage preparation choices. A preparation gate now also appears before Shu's boss arena.
- Shu's directional character animations and hurt/attack poses, damage knockback, scientist introduction/dialogue, boss phases/animations/lighting, blood sample collection, mission saves/continue, and laboratory conclusion.

## Combined progression

| Route | Scene | Requirement |
| --- | --- | --- |
| First Steps → High Road → Sky Siege | MainLevel, Level2, Level3 | Complete each main level to advance. |
| The Mutant | BossLevel | Complete Sky Siege. |
| The Vault, optional secret course | VaultLevel | Perfect clears of all three main levels, preserving the original all-main-coins unlock. |
| Dr. Lal's laboratory ending | SecretLevel | Complete the boss mission, recover the blood sample, and recover Shu's 120 funding coins across the three main levels and boss stage. |

The original secret scene was preserved as **VaultLevel**; Shu's laboratory keeps its imported **SecretLevel** filename and is level 6 internally. The Vault's 45 optional coins are recorded separately and do not increase story funding. Six gameplay scenes plus TitleScreen are included in the global build scene list. Previously distributed demos do not contain this merge and need rebuilding.

## Verification on December 2, 2026

Controlled checks ran through Unity 6000.6.0f1 on Windows. These are targeted Editor checks, not uninterrupted player playthroughs.

- Wall test passed in both directions: 5.474 units of downward movement over 0.6 seconds while holding toward the wall.
- Fair melee distance/vertical separation, windup dodge, cover, bullet near miss, and direct hit passed.
- Ranger damage stayed at 20; normal/upgraded knockback speeds measured 3.25/8.75. Ten-round reload completed in 5.048 seconds; upgrading canceled reload and allowed repeated shots without consuming ammo.
- Start/checkpoint respawn, falling during invincibility, zero-life Game Over, and scene reload reset passed.
- Every gameplay scene loaded with all three classes, visible character art, accepted attacks, correct coin totals, and one audio manager.
- Regular enemy corpses remained and ignored player collision. Boss damage dispatched through EnemyHealth correctly; phase two and death completed.
- Secret unlock rejected partial coins, accepted all three main perfect clears, and retained perfect clears after a poorer replay. Laboratory entry rejected missing boss/sample requirements and accepted the completed mission/funding state. Optional Vault coins did not change funding requirements. Temporary completion keys used by the check were restored.
- Title, sound, controls, and six-course level-select menus passed text/layout checks at the current view size.
- Music transitions/mute and all seven tutorial lessons, skip, and replay passed.
- Boss preparation choices passed: safe 100 health/3 lives; risky 50 health/1 life with 60/90/90 damage for Ranger/Fighter/Swordsman, correct HUD, Game Over, and reset.
- All seven build scenes had zero missing scripts. Native support pieces had no nonuniform stretching in the audited scenes.
- Final Console state: zero errors, zero current warnings, no compilation failure. Play Mode was stopped and temporary auto-ticking disabled.

Remaining verification: complete course playthroughs and all-coin reachability with each class, boss difficulty/balance with real input, story pacing, save/continue across application restarts, multiple display sizes, and fresh Windows/Mac standalone builds. The older TEST_RESULTS.md describes its own earlier commit, not certification of this combined branch.

## Review and rollback

Open the separate **RunnerMerge** project in Unity and use `Assets/Scenes/TitleScreen.unity`. The original project and its GitHub branch remain the fallback. Review this combined branch before merging it into the usual development branch or distributing a rebuilt demo.
