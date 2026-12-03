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
- Designed original pixel-art character sprites for the Swordsman, Ranger, Fighter/Brawler, The Mutant, Dr. Lal, and the mission syringe.
- Implemented a reusable, code-driven character animation system with directional walking, jumping, attacking, turning, idle poses, and hurt animations for all three playable classes.
- Corrected sprite slicing, animation frame assignments, directional rendering, animation timing, and transitions between character actions.
- Added directional player damage reactions and knockback, with character-specific hurt animations.
- Developed an original storyline involving an invasion from another universe, the transformation of humans, William McCoy/The Mutant, Dr. Lal, and Volunteer 0018.
- Added a first-launch narrative introduction that establishes the storyline and mission objectives before the main menu.
- Implemented animated scientist portraits and timed in-game dialogue that communicates mission objectives, warnings, and narrative developments without interrupting normal player movement.
- Added a ruined laboratory's empty final chamber and a preparation choice: full health/three lives or half health/one life with upgraded abilities and triple damage.
- Designed and implemented The Mutant boss level, including a laboratory infiltration section, enemies, hazards, collectible coins, an alien checkpoint, and a dedicated boss arena.
- Implemented a multi-phase boss encounter with health-dependent attack patterns, fireball attacks, attack warnings, hurt animations, and a persistent defeated boss body.
- Added gradual emergency lighting during the boss's second phase, with normal lighting restored following its defeat.
- Implemented an alien checkpoint with healing and conditional extra-life recovery.
- Added blood sample collection through player interaction, an animated syringe inventory indicator, and persistent sample tracking.
- Implemented mission-specific research funding through persistent coin collection, requiring all 120 designated funding coins before laboratory access.
- Added level replay mechanics that allow players to recover previously missed coins without duplicating collected coins or repeating a completed boss encounter.
- Designed and implemented Dr. Lal's laboratory level, including environmental artwork, a peaceful final passage, animated scientist sprites, and the concluding conversation.
- Added a final narrative sequence with controlled camera positioning and an automatic conclusion screen.
- Added mission persistence and continuation, retaining relevant progression, research funding, and blood sample collection across gameplay sessions.
- Integrated existing enemy, platform, hazard, checkpoint, coin, and exit artwork into the newly developed levels to maintain visual consistency.
- Added original synthesized sound effects, five music themes, sound controls, and a skippable/replayable first-level tutorial.
- Redesigned the title screen with background motion and class showcases.
- Improved wall friction, melee reach, attack wind-up/dodging, cover checks, bullet hitboxes, and normal Ranger knockback.
- Successfully combined Giancarlo's and Shu's independently developed projects, preserving their respective gameplay, narrative, visual, and technical contributions.
- Reconciled campaign progression, scene references, character animation assignments, and mission requirements across all six gameplay scenes.
- Prepared Windows and Mac demo packages; corrected Mac archive executable permissions.
- Conducted iterative manual playtesting, AI-assisted development checks, debugging, and gameplay refinements throughout development.

## Unfinished work

- The combined project includes the completed boss encounter and laboratory ending from Shu; see [merge notes](MERGE_NOTES.md). Further boss difficulty and class balancing may benefit from additional playthroughs.
- Full difficulty/class balancing and complete standalone playthroughs across every class and course combination remain necessary.
- Targeted Editor checks were performed, but there is no committed automated test suite.
- The final combined version was accepted following a successful playthrough reported by Giancarlo on December 2, 2026. The Mac version was also reported to work and run smoothly; see [testing results](TEST_RESULTS.md).
- Shared demos may lag behind future source updates and must be rebuilt to include subsequent changes.
- Additional standalone testing across different Windows and macOS devices, hardware configurations, and display sizes remains beneficial.

## Further work considered

Broader device testing, additional balancing, accessibility improvements, and polish based on tester feedback remain next steps.
