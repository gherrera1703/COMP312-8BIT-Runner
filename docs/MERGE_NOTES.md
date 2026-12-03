# Combined runner project

This branch combines the latest runner at `db2c740` with Shu's editable project supplied in `Archive.zip`. The original `feature/level-development` checkout remains unchanged. The combined project is on `merge/shu-implementations`.

December 2 correction: The Vault is Stage 4. Physically entering its final room automatically records its completion and loads Shu's mission (Stage 5), followed by the laboratory ending (Stage 6). It no longer appears after the boss. The original saved animation references in the combined Vault were empty; references have been repaired in every gameplay scene and verified after reopening each scene. The earlier non-null-sprite check was insufficient because a placeholder is also a sprite.

## What was kept

- Current wall-friction fix, melee reach/windup/dodge/cover checks, smaller bullet hitboxes, reduced normal Ranger knockback, and stronger upgraded knockback.
- Ten-round Ranger magazines, five-second reload, unlimited upgraded ammo, red crescent shockwaves, impact art, sound/music, tutorial, and polished title screen.
- Three lives, start/checkpoint respawns, retained enemy corpses, connected platform supports, and the existing 45-coin secret course.
- Full-health/three-life versus half-health/one-life/triple-damage preparation choices remain at Shu's boss arena. The Vault's old preparation doorway now transfers the player into Shu's mission.
- Shu's directional character animations and hurt/attack poses, damage knockback, scientist introduction/dialogue, boss phases/animations/lighting, blood sample collection, mission saves/continue, and laboratory conclusion.

## Combined progression

| Route | Scene | Requirement |
| --- | --- | --- |
| First Steps → High Road → Sky Siege | MainLevel, Level2, Level3 | Complete each main level to advance. |
| Stage 4: The Vault | VaultLevel | Perfect clears of all three main levels, preserving the original all-main-coins unlock. Enter its final room to continue. |
| Stage 5: The Mutant / Shu's mission | BossLevel | Enter the final room at the end of The Vault. |
| Dr. Lal's laboratory ending | SecretLevel | Complete the boss mission, recover the blood sample, and recover Shu's 120 funding coins across the three main levels and boss stage. |

The original secret scene was preserved as **VaultLevel**; Shu's laboratory keeps its imported **SecretLevel** filename and is level 6 internally. The Vault's 45 coins are recorded separately and do not increase story funding. Six gameplay scenes plus TitleScreen are included in the global build scene list. Previously distributed demos do not contain this merge and need rebuilding.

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

Follow-up verification: 18 fresh scene/class spawns used normal Start initialization, without calling ApplyClass from the test. Every spawn selected its matching animation set and a sprite from Assets/Sprites. All scenes retained three non-null animation references after saving and reopening. Actual trigger contact at the Stage 4 doorway loaded BossLevel with the boss and sample objects present, recorded Vault completion, and kept the boss preparation choice. A save fixture verified old boss/Vault stage-number migration and that it runs only once; the existing saved mission was restored afterward. Console ended with zero errors and no compilation failure. Play Mode and temporary auto-ticking were stopped.

## Review and rollback

Platform appearance correction: Removed the contrast borders from all 99 platforms and restored their original appearance. Only the three raised boss perches now have green residue, animated falling drops, and small floor splashes. This is decorative liquid with no extra collision or damage. Runtime checks verified exactly three leaking platforms, 27 moving drops constrained between the perches and floor, unchanged main-floor marking, and no remaining contrast-border objects in the boss scene. A camera capture verified the result; Console ended with zero errors. This supersedes the broad platform-outline update below.

Follow-up balance/visibility update: Brawler punches deal 30 damage normally and 60 at the ordinary Level 2 upgrade; the existing triple buff scales the upgraded punch to 180. Bright walkable rims, end markers, and dark outlines were added to 99 platforms across all six gameplay scenes, with no added colliders. A boss-arena camera capture confirmed the platform edges stand out against the laboratory background. Losing a life now retains boss damage and its second phase while still resetting position and clearing attacks. Controlled punches dealt 30/60 damage to an enemy, and the boss retained 700 health through two player deaths. Full level restart behavior is unchanged; earlier notes describing health restoration after every life are superseded by this update.

Boss/coin update, December 2: The boss now uses a kinematic Rigidbody2D to hop between its floor position and three raised platforms, with a shooting pause between hops. Shots aim at the player's locked position from either side and different heights. Phase two shortens hop duration by 20%. The health bar and blood sample follow the boss; player respawn resets movement and boss health; defeat stops movement. Controlled runtime checks observed all four landing points, airborne motion, projectiles aimed downward, a following sample, and no movement after death. An isolated reset check measured approximately 1.23-second normal hops versus 0.91-second phase-two hops at the sampled frame boundaries and confirmed restored boss health/position after a player death. Full fight balancing still needs human playthroughs.

The Vault unlock now checks every coin and all three clears in the active mission. A controlled test with saved historical perfect clears remained locked with zero current-mission coins, stayed locked with 99 Stage 1–3 coins even after collecting other scenes' coins, and unlocked after the 100th main-level coin. Temporary save-key changes were restored. This supersedes the earlier historical-perfect-clear unlock description.

Open the separate **RunnerMerge** project in Unity and use `Assets/Scenes/TitleScreen.unity`. The original project and its GitHub branch remain the fallback. Review this combined branch before merging it into the usual development branch or distributing a rebuilt demo.
