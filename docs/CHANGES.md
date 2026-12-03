# Changes from the pre-existing project

## Starting point

This work extended an existing Unity 2D platformer prototype with simple block graphics, a short main level, movement, enemy behavior, combat, hazards, and a finish marker. Git history provides the tracked implementation history.

## Implemented changes

- Expanded the fixed main level and added High Road, Sky Siege, and The Vault, with progressively harder routes.
- Added falling deaths, start/checkpoint respawns, three lives, Game Over, retry, and level transitions.
- Added coins, local unlock saves, and a secret course unlocked by collecting every coin and finishing all three main levels.
- Added class selection, half-coin upgrades, Ranger ammunition/reloads, upgraded unlimited ammo, Fighter knockback, and Swordsman red crescent shockwaves.
- Added shooting enemies, attack warnings, projectile/impact sprites, enemy death animations, and persistent defeated bodies.
- Added class and enemy sprites/animations, coin animation, themed scenery, platform supports, hazards, checkpoint beacons, and exit portals.
- Added a ruined laboratory's empty final chamber and a preparation choice: full health/three lives or half health/one life with upgraded abilities and triple damage.
- Added original synthesized sound effects, five music themes, sound controls, and a skippable/replayable first-level tutorial.
- Redesigned the title screen with background motion and class showcases.
- Improved wall friction, melee reach, attack wind-up/dodging, cover checks, bullet hitboxes, and normal Ranger knockback.
- Prepared Windows and Mac demo packages; corrected Mac archive executable permissions.

## Unfinished work

- The combined branch now includes the boss encounter and laboratory ending from Shu; see [merge notes](MERGE_NOTES.md). Their balance still needs complete playthroughs.
- Full difficulty/class balancing and complete standalone playthroughs remain necessary.
- Targeted Editor checks were performed, but there is no committed automated test suite.
- Shared demos may lag behind source updates and must be rebuilt to include the latest changes.
- Packaging a Mac app from Windows is not the same as verifying the current game on a Mac.

## Further work considered

Broader device testing, additional balancing, and polish based on tester feedback remain next steps.
