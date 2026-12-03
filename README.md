# COMP 312 - 8-Bit Runner

A Unity 2D platform action game developed for COMP 312: Open Source Computing at Loyola University Chicago.

## Developers

- Giancarlo Herrera
- Shu Perez

## Current status

Final course-project version. Giancarlo's and Shu's projects were successfully combined, preserving the latest gameplay fixes alongside Shu's animations, scientist story, boss encounter, and laboratory ending. Giancarlo reported a successful playthrough and accepted this version on December 2, 2026. See [team contributions](docs/CONTRIBUTIONS.md), [merge notes](docs/MERGE_NOTES.md), and [testing results](docs/TEST_RESULTS.md) for details and testing limits.

## Download and play

Download a complete playable ZIP from the [latest GitHub release](https://github.com/gherrera1703/COMP312-8BIT-Runner/releases/latest). Unity is not needed to play these downloads.

Mac runtime check: Giancarlo confirmed on December 2, 2026 that the Mac version worked and ran smoothly. See [testing results](docs/TEST_RESULTS.md) for the recorded scope.

- [Windows PC — 64-bit](https://github.com/gherrera1703/COMP312-8BIT-Runner/releases/download/v1.0.0/8BitRunner-v1.0.0-Windows-x64.zip)
- [Mac — Apple silicon and Intel](https://github.com/gherrera1703/COMP312-8BIT-Runner/releases/download/v1.0.0/8BitRunner-v1.0.0-macOS-Universal.zip)

Extract the entire ZIP before launching. Windows users must keep the executable with its Data folder, runtime, and DLLs. Mac users must keep the complete `.app` bundle. See [download instructions](docs/DOWNLOADS.md). GitHub's automatically generated **Source code** ZIP is for development, not a playable build.

## Run the game

1. Clone this repository or download and extract it.
2. In Unity Hub, select **Add project from disk** and choose the repository folder containing `Assets`, `Packages`, and `ProjectSettings`.
3. Open with **Unity 6000.6.0f1** and allow packages and scripts to import.
4. Open `Assets/Scenes/TitleScreen.unity` and press **Play**.
5. Select **Play**, choose a class, and begin Level 1.

The source project requires Unity. Windows and Mac demo packages have also been prepared separately; those demos may be older than the current source.

## Controls

| Action | Control |
| --- | --- |
| Move | A / D or left / right arrows |
| Jump | Space |
| Class attack | J |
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

## Survival and game flow

- Start each level with 100 health and three lives.
- Cyan checkpoint flags turn green when activated and become your respawn location.
- Running out of health or falling below the map costs one life.
- The first two deaths respawn you with full health. Losing the last life ends the attempt.
- Damage briefly flashes the player red and grants short invincibility. Falling still kills during invincibility.
- Orange enemies warn before firing. Solid platforms block projectiles.
- The title, class selection, controls, level select, pause, victory, and Game Over screens provide the full play/replay loop.

## Project structure

- `Assets/Scripts/PlayerMovement.cs`: movement, jump buffering, and ledge grace time.
- `Assets/Scripts/PlayerHealth.cs`: damage, lives, checkpoints, and respawning.
- `Assets/Scripts/PlayerAttack.cs`: class attacks, Ranger ammunition, and upgrades.
- `Assets/Scripts/EnemyPatrol.cs`, `EnemyAttack.cs`, and `EnemyHealth.cs`: enemy behavior and combat.
- `Assets/Scripts/PlayerProjectile.cs` and `EnemyProjectile.cs`: projectile movement and hits.
- `Assets/Scripts/GameFlow.cs`: menus, class selection, and level transitions.
- `Assets/Scripts/CampaignProgress.cs`: saved unlocks and perfect clears.
- `Assets/Scripts/PlayerProgress.cs`, `CoinPickup.cs`, and `Checkpoint.cs`: collectibles and progression.

Unity generates `Library`, `Temp`, `Logs`, and `UserSettings` locally; they are excluded from version control. Keep Unity `.meta` files with their associated assets.

## Validation and next steps

Development checks have covered script compilation, menu navigation, scene loading, unlock logic, checkpoint/life handling, class damage and upgrades, Ranger reloading, and calculated jump reach. These checks do not replace a complete playthrough with every class.

Use the [playtest checklist](docs/PLAYTEST.md) for the next testing pass. Priorities are class balance, enemy edge behavior, and complete standalone-build playthroughs.

## Built with

Unity, C#, TextMeshPro / uGUI, Git, and GitHub. The project includes Unity's Pipeline package for local Editor tooling.

## License

This project is licensed under the [MIT License](LICENSE).

## Submission documentation

Repository: https://github.com/gherrera1703/COMP312-8BIT-Runner

- [Mission statement](MISSION.md)
- [Changes from the pre-existing project and unfinished work](docs/CHANGES.md)
- [Testing procedure with actions and expected results](docs/TESTING.md)
- [Team contributions](docs/CONTRIBUTIONS.md)

Sound settings are available on the title/pause menus. The level-one tutorial can be skipped or replayed from pause. Upgraded Swordsman shockwaves use red crescent sprites. Upgraded Ranger has stronger knockback than normal Ranger.

The Vault's final-room doorway loads Shu's BossLevel mission. Before the boss arena, choose full health/three lives, or half health/one life with Secret Level 3, upgraded abilities and triple damage (Ranger 60, Fighter/Brawler 180, Swordsman 90).

For a Windows demo, distribute the complete build directory, including the Data folder, Mono runtime and DLLs. For macOS, preserve the full app bundle and executable permissions. Test the extracted package on the intended device.
