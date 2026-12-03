# COMP 312 - 8-Bit Runner

A Unity 2D platform action game developed for COMP 312: Open Source Computing at Loyola University Chicago.

## Developers

- Giancarlo Herrera
- Shu Perez

See [team contributions](docs/CONTRIBUTIONS.md) for individual creative and technical contributions.

## Current status

Final course-project version. Giancarlo's and Shu's projects were successfully combined, preserving the latest gameplay fixes alongside Shu's animations, scientist story, boss encounter, and laboratory ending. Giancarlo reported a successful playthrough and accepted this version on December 2, 2026. See [team contributions](docs/CONTRIBUTIONS.md), [merge notes](docs/MERGE_NOTES.md), and [testing results](docs/TEST_RESULTS.md) for details and testing limits.

## Download and play

Download a complete playable ZIP from the [latest GitHub release](https://github.com/gherrera1703/COMP312-8BIT-Runner/releases/latest). Unity is not needed to play these downloads.

Mac runtime check: Giancarlo confirmed on December 2, 2026 that the Mac version worked and ran smoothly. See [testing results](docs/TEST_RESULTS.md) for the recorded scope.

- [Windows PC — 64-bit](https://github.com/gherrera1703/COMP312-8BIT-Runner/releases/download/v1.0.0/8BitRunner-v1.0.0-Windows-x64.zip)
- [Mac — Apple silicon and Intel](https://github.com/gherrera1703/COMP312-8BIT-Runner/releases/download/v1.0.0/8BitRunner-v1.0.0-macOS-Universal.zip)

Extract the entire ZIP before launching. Windows users must keep the executable with its Data folder, runtime, and DLLs. Mac users must keep the complete `.app` bundle. See [download instructions](docs/DOWNLOADS.md). GitHub's automatically generated **Source code** ZIP is for development, not a playable build.

## Story and mission

Three years ago, an invasive species from another universe arrived on Earth, believing themselves to be superior and destined to claim and rule the planet. Humans were forced into hiding as the invaders used advanced technology to transform Earth's environment.

Their experiments eventually extended beyond the environment. One year ago, William McCoy was captured and became the first experimental human subject. Transformed beyond recognition, he became known as **The Mutant**.

Dr. Lal, a Professor of Biology and Anthropology, has dedicated her research to reversing the transformation. Developing a cure requires both research funding and a blood sample from The Mutant.

Seventeen volunteers have attempted the mission. None have made it back.

The player assumes the role of **Volunteer 0018**, tasked with completing three primary objectives:

- Collect the coins necessary to fund Dr. Lal's research.
- Locate The Mutant, defeat him, and retrieve a blood sample using the provided syringe.
- Return to Dr. Lal's laboratory with the research funding and blood sample.

A narrative introduction establishes the storyline before the main menu on the player's first launch. Throughout the campaign, Dr. Lal communicates with the player through animated dialogue, providing instructions, warnings, and encouragement.

## Run the game

1. Clone this repository or download and extract it.
2. In Unity Hub, select **Add project from disk** and choose the repository folder containing `Assets`, `Packages`, and `ProjectSettings`.
3. Open with **Unity 6000.6.0f1** and allow packages and scripts to import.
4. Open `Assets/Scenes/TitleScreen.unity` and press **Play**.
5. Complete the narrative introduction if this is your first launch.
6. Select **Play**, choose a class, and begin Level 1.

The source project requires Unity. Windows and Mac demo packages have also been prepared separately; those demos may be older than the current source.

## Controls

| Action | Control |
| --- | --- |
| Move | A / D or left / right arrows |
| Jump | Space |
| Class attack | J |
| Collect blood sample | E |
| Pause / resume | Esc |
| Restart after Game Over | R or Try Again |

## Classes and upgrades

| Class | Base attack | Half-coin upgrade |
| --- | --- | --- |
| Ranger | Gun pellets deal 20 damage. A 10-round magazine reloads automatically in 5 seconds. | Faster shots, longer range, unlimited ammo, and no reload. An active reload is canceled immediately. |
| Fighter / Brawler | Short-range punches deal 30 damage. | 60 damage, faster punches and double knockback. |
| Swordsman | Slashes deal 30 damage with longer reach than punches. | Faster slashes and traveling shockwaves that deal 30 damage. An enemy already hit by a slash is not damaged again by that swing's shockwave. |

Collect half the coins in the current level to upgrade once. Odd totals round up. A cyan **LEVEL UP!** message appears above the player, and the HUD shows class and upgrade status.

Your class carries between levels. Mission coins and earned per-level upgrades survive retries and revisits in the combined version. A new mission starts fresh. The separate Secret Level 3 preparation buff resets on a level restart. Ranger respawns with a full magazine.

## Character artwork and animation

All three playable classes feature original pixel-art character designs and class-specific animations.

The reusable, code-driven character animation system supports:

- Directional idle poses and walking animations.
- Directional jumping animations.
- Character-specific attacks and weapon movements.
- Turning transitions and persistent facing direction.
- Directional hurt animations and damage reactions.
- Animation priorities for movement, attacks, and received damage.
- Integration with existing movement, combat, health, and class selection systems.

The Swordsman features sword unsheathing, slashing, and sheathing animations. The Ranger features gun-firing animations, while the Fighter/Brawler features directional punching animations.

The Mutant and Dr. Lal also feature dedicated original sprite artwork and animation systems. The Mutant has distinct attack and hurt animations for its combat phases, as well as a persistent death pose. Dr. Lal has standing and portrait dialogue animations.

Sprite sheets use pixel-art-compatible import settings and individually assigned animation frames to preserve consistent character proportions and rendering.

## Campaign

All courses have fixed layouts. Later levels add more demanding platforming, enemies, and hazards.

| Level | Name | Scene | Coins | Checkpoints |
| --- | --- | --- | --- | --- |
| 1 | First Steps | `Assets/MainLevel.unity` | 28 | 3 |
| 2 | High Road | `Assets/Scenes/Level2.unity` | 33 | 2 |
| 3 | Sky Siege | `Assets/Scenes/Level3.unity` | 39 | 2 |
| 4 | The Vault | `Assets/Scenes/VaultLevel.unity` | 45 | 2 |
| 5 | The Mutant | `Assets/Scenes/BossLevel.unity` | 20 | Alien checkpoint |
| Ending | The Laboratory | `Assets/Scenes/SecretLevel.unity` | 0 | Story finale |

Complete main levels in order to unlock the next one. To unlock **The Vault**, collect every coin **and finish** each of the three main levels in the current mission: 100 main-level coins in total. Previous missions' perfect clears do not bypass this requirement. Coins from The Vault or Shu's mission do not substitute for missing Stage 1–3 coins.

Perfect clears and level unlocks are saved locally with Unity PlayerPrefs. You can replay completed levels to earn missing perfect clears; a later replay with fewer coins does not erase an earned perfect clear.

After Sky Siege, enter Stage 4, The Vault. Entering its final room automatically takes you to Shu's mission and The Mutant. Recover the blood sample and all 120 research-funding coins from the three main levels and boss stage to enter Dr. Lal's laboratory. The Vault's 45 coins do not increase the funding requirement. Use Continue Mission on the title screen to resume a saved mission. See [merge notes](docs/MERGE_NOTES.md).

The Mutant hops between three raised platforms and its starting position, pausing to fire aimed shots at the player. Its second-phase hops are faster. The platforms also support the player. Losing a life resets the boss position and attacks while preserving its remaining health and phase; defeating it stops its movement. Only the three raised boss platforms drip animated green liquid onto the floor as a visual marker; other platforms keep their original artwork. The liquid adds no damage or collision.

### The Mutant encounter

The boss level introduces an alien laboratory environment containing ordinary enemies, hazards, research-funding coins, and a dedicated boss arena.

An alien checkpoint provides recovery before the encounter.

The Mutant features two combat phases, health-dependent attack behavior, fireball attacks, attack warnings, and distinct attack and hurt animations. The second phase begins when its health falls below half.

The arena gradually transitions to emergency lighting during the second phase. Normal lighting returns following the boss's defeat.

After defeating The Mutant, its body remains in the arena. The player must approach the body and press **E** to collect the blood sample. The syringe inventory indicator animates to represent successful collection.

Dr. Lal provides additional dialogue following the encounter. The mission cannot be completed without the required blood sample and research funding.

### Research funding and mission persistence

Coins serve both a gameplay and narrative purpose. They provide class upgrades and fund Dr. Lal's research into reversing the transformation.

The research-funding requirement consists of:

| Course | Research-funding coins |
| --- | --- |
| First Steps | 28 |
| High Road | 33 |
| Sky Siege | 39 |
| The Mutant | 20 |
| **Total** | **120** |

The Vault's 45 coins are tracked separately and do not count toward research funding.

Mission-specific coin collection is persistent, allowing players to recover previously missed coins without repeatedly collecting the same funding coins.

Blood sample collection and relevant mission progression are retained through the mission save system. A completed boss encounter does not need to be repeated solely to recover missing research funding.

### The Laboratory

After completing the required mission objectives, the player travels to Dr. Lal's laboratory.

The laboratory level features an outdoor ruined environment, remaining enemy encounters, a peaceful final passage, and an interior laboratory environment.

Upon reaching Dr. Lal, the final conversation begins. The camera remains positioned on the concluding area while the dialogue plays, followed by the conclusion screen.

The ending completes Volunteer 0018's mission and establishes the next stage of Dr. Lal's research.

## Survival and game flow

- Start each level with 100 health and three lives.
- Cyan checkpoint flags turn green when activated and become your respawn location.
- Running out of health or falling below the map costs one life.
- The first two deaths respawn you with full health. Losing the last life ends the attempt.
- Damage briefly flashes the player red and grants short invincibility. Falling still kills during invincibility.
- Orange enemies warn before firing. Solid platforms block projectiles.
- Character-specific hurt animations and directional knockback provide additional feedback when damage is received.
- Dr. Lal's timed dialogue provides narrative and mission guidance while allowing normal gameplay to continue.
- The mission syringe indicator communicates blood sample collection status.
- The title, class selection, controls, level select, pause, victory, and Game Over screens provide the full play/replay loop.
- The narrative introduction and laboratory conclusion establish the beginning and ending of the campaign.

## Project structure

### Core gameplay

- `Assets/Scripts/PlayerMovement.cs`: movement, jump buffering, and ledge grace time.
- `Assets/Scripts/PlayerHealth.cs`: damage, lives, checkpoints, and respawning.
- `Assets/Scripts/PlayerAttack.cs`: class attacks, Ranger ammunition, and upgrades.
- `Assets/Scripts/EnemyPatrol.cs`, `EnemyAttack.cs`, and `EnemyHealth.cs`: enemy behavior and combat.
- `Assets/Scripts/PlayerProjectile.cs` and `EnemyProjectile.cs`: projectile movement and hits.
- `Assets/Scripts/GameFlow.cs`: menus, class selection, and level transitions.
- `Assets/Scripts/CampaignProgress.cs`: saved unlocks and perfect clears.
- `Assets/Scripts/PlayerProgress.cs`, `CoinPickup.cs`, and `Checkpoint.cs`: collectibles and progression.

### Character animation

- `Assets/Scripts/PlayerCharacterAnimation.cs`: code-driven player animation playback, directional facing, animation transitions, and action priorities.
- `Assets/Scripts/PlayerCharacterAnimationSet.cs`: character-specific animation frame assignments and playback settings.
- `Assets/Scripts/ScientistAnimation.cs`: Dr. Lal's standing and portrait dialogue animations.
- `Assets/Scripts/ScientistAnimationSet.cs`: scientist animation frames and playback settings.

### Boss encounter and mission systems

- `Assets/Scripts/BossAnimation.cs`: boss animation playback, combat poses, and death sequence.
- `Assets/Scripts/BossAnimationSet.cs`: boss animation frames and playback settings.
- `Assets/Scripts/BossHealth.cs`: boss-specific damage, health phases, and defeat behavior.
- `Assets/Scripts/BossAttack.cs`: boss combat behavior, attack timing, and fireball attacks.
- `Assets/Scripts/BossArenaLighting.cs`: health-dependent environmental lighting and lighting transitions.
- `Assets/Scripts/BossBloodSample.cs`: blood sample interaction and collection.
- `Assets/Scripts/BossLevelExit.cs`: boss-level completion and mission-specific exit requirements.
- `Assets/Scripts/MissionInventory.cs`: mission inventory, persistent funding, and mission-specific progression.
- `Assets/Scripts/LaboratoryPassage.cs`: laboratory passage behavior.
- `Assets/Scripts/GameplayHUD.cs`: gameplay interface, class information, progression, and mission inventory indicators.

### Artwork and scenes

- `Assets/Sprites/`: original character sprite sheets, animation frames, mission artwork, and environmental assets.
- `Assets/Sprites/Animations/`: character-specific animation assets and frame assignments.
- `Assets/Sprites/Backgrounds/`: environmental background artwork.
- `Assets/Art/`: additional environmental, enemy, platform, and gameplay artwork.
- `Assets/Scenes/`: title screen, additional gameplay levels, The Vault, boss encounter, and laboratory ending.
- `Assets/Editor/`: development tools and Editor-specific utilities.

Unity generates `Library`, `Temp`, `Logs`, and `UserSettings` locally; they are excluded from version control. Keep Unity `.meta` files with their associated assets.

## Validation and next steps

Development checks have covered script compilation, menu navigation, scene loading, unlock logic, checkpoint/life handling, class damage and upgrades, Ranger reloading, and calculated jump reach.

Additional development checks and iterative manual playtesting covered character animation playback, sprite rendering, directional transitions, boss attack timing, boss phases, environmental lighting, blood sample collection, persistent funding, mission progression, scientist dialogue, laboratory layout, and visual integration.

Shu conducted iterative manual playtesting and refinement during development on macOS. Giancarlo subsequently tested and accepted the final combined version on December 2, 2026.

These checks do not replace a complete playthrough with every class or verification across every supported device.

Use the [playtest checklist](docs/PLAYTEST.md) for the next testing pass. Priorities are class balance, enemy edge behavior, boss difficulty, mission persistence, and complete standalone-build playthroughs.

See [testing results](docs/TEST_RESULTS.md) for documented testing scope, observed results, and remaining verification.

## Built with

Unity, C#, TextMeshPro / uGUI, Git, and GitHub. The project includes Unity's Pipeline package for local Editor tooling.

Development also incorporated original pixel-art sprite creation, environmental artwork, code-driven animation systems, narrative design, and AI-assisted implementation, debugging, and validation.

## License

This project is licensed under the [MIT License](LICENSE).

Copyright (c) 2026 gherrera1703

Copyright (c) 2026 sperez-808

Original creative and technical contributions are credited to their respective contributors. Third-party assets, dependencies, and the Unity game engine remain subject to their respective licenses.

## Submission documentation

Repository: https://github.com/gherrera1703/COMP312-8BIT-Runner

- [Mission statement](MISSION.md)
- [Changes from the pre-existing project and unfinished work](docs/CHANGES.md)
- [Testing procedure with actions and expected results](docs/TESTING.md)
- [Team contributions](docs/CONTRIBUTIONS.md)
- [Combined project integration and merge notes](docs/MERGE_NOTES.md)
- [Testing results](docs/TEST_RESULTS.md)
- [Playtest checklist](docs/PLAYTEST.md)
- [Download instructions](docs/DOWNLOADS.md)

Sound settings are available on the title/pause menus. The level-one tutorial can be skipped or replayed from pause. Upgraded Swordsman shockwaves use red crescent sprites. Upgraded Ranger has stronger knockback than normal Ranger.

The Vault's final-room doorway loads Shu's BossLevel mission. Before the boss arena, choose full health/three lives, or half health/one life with Secret Level 3, upgraded abilities and triple damage (Ranger 60, Fighter/Brawler 180, Swordsman 90).

For a Windows demo, distribute the complete build directory, including the Data folder, Mono runtime and DLLs. For macOS, preserve the full app bundle and executable permissions. Test the extracted package on the intended device.
