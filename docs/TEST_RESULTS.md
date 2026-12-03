# Test results — December 2, 2026

## Final combined-version acceptance

### Mac runtime confirmation

On December 2, 2026, Giancarlo Herrera confirmed that the Mac version worked and ran smoothly. This records a successful user-reported Mac runtime playtest of the final release. Exact Mac model, macOS version, class, duration, and per-level checklist coverage were not supplied; this does not certify every Mac or every class/course combination. BUILD_INFO.json retains the verification state at build time; this user confirmation was received after publication.

On December 2, 2026, Giancarlo Herrera reported that he had played the final combined game and that it worked well, and selected it as the final version. The gameplay source at acceptance was `7ca61b6`. This is a user-reported successful playthrough. Class, device, build type, and individual checklist results were not supplied, so the report does not mark all class/platform combinations as passed. The earlier controlled-check session below retains its original tested commit and scope.

## Session

- Tester: Codex, using controlled Unity Editor checks; no human playthrough is attributed to Giancarlo Herrera or Shu Perez.
- Tested game commit: `ad0c284de7f6d7f7b8dec81dd5f21254e86b4e45` on `feature/level-development`.
- Environment: Windows PC, Unity 6000.6.0f1, Editor Play Mode. Existing local GraphicsSettings, UnityConnectSettings, and Unity Learn preference differences were present; this was not a clean-clone or standalone-build test.
- Coverage: all four gameplay scenes and TitleScreen; Ranger, Fighter, and Swordsman in the targeted checks listed below.
- Method: temporary C# evaluations in the running Editor. Depending on the check, enemies/movement were disabled, bodies frozen, objects repositioned, and methods/UI button callbacks invoked directly. These isolate behavior and do not prove keyboard/mouse usability or complete course reachability.
- Summary: **12 controlled checks passed; 0 failed.** Compilation was not in progress or failed; the Console reported zero current errors before and after the session. The historical warning counter was 37 at both checks; no new warnings were added.
- Evidence: [raw outputs](testing-results/2026-12-02.json). These are archived observations, not a maintained automated test suite.

## Observed checks

| Check | Result | Expected and observed behavior |
| --- | --- | --- |
| Title menu | Pass | Five active title buttons; text fits at the current Editor view size; Level Select, Controls, Sound, and Play callbacks show the expected pages. Two sound sliders appear. |
| Wall sliding | Pass | While pushing into a rough wall for 0.6 seconds, a control body fell 0 units; the player movement body fell 5.474 units on both left and right walls. |
| Fair combat | Pass | Distant and vertically separated melee attacks caused no damage; dodging the windup avoided damage; solid cover blocked melee. A valid close strike dealt 20 damage. A bullet near miss caused no damage; a direct bullet dealt 10. |
| Ranger knockback | Pass | Normal and upgraded pellets each dealt 20 damage. Measured horizontal enemy speed after impact was 3.25 normally and 8.75 upgraded. |
| Audio and tutorial startup | Pass | One audio manager, advancing CityTheme samples, a playing Coin effect, 15 non-silent effect clips, five music clips, working category mute, two sound sliders, and a loaded first-level tutorial. Settings were restored without saving the temporary mute. |
| Tutorial lesson progression | Pass | Controlled movement, buffered jump, attack, coin pickup, checkpoint contact, and coin threshold advanced through all seven lessons to the goal prompt; tutorial text fit the current view. |
| Tutorial controls and scene music | Pass | Skip dismissed the tutorial and replay reset it. Level2, Level3, SecretLevel, and TitleScreen selected ForestTheme, SkyTheme, LabTheme, and MenuTheme. Each had one audio manager and no first-level tutorial objects. |
| Campaign scene checks | Pass | Upgraded red crescents faced both directions; upgraded Ranger knockback trails appeared. Level2/Level3/SecretLevel had 7/9/10 enemies and 33/39/45 coins. Background coverage held at sampled camera positions; the distant dungeon enlarged toward the sky-level finish. The final arena checkpoint, landing, camera bounds, and absence of monsters were verified. |
| Themed hazards and checkpoints | Pass | Contact with the first hazard in each of the four levels dealt 25 damage. Each level's first checkpoint activated with its beacon component. This sampled one hazard per level, not every hazard boundary. |
| Final-room prompt | Pass | Entering the gate paused gameplay, displayed both choices, and produced no text overflow at the current view size. |
| Final-room choices | Pass | Restore gave 100 health and three lives; a subsequent death left two lives and restored health. Secret choice gave 50 health, one life, upgraded abilities, and damage values 60/90/90 for Ranger/Fighter/Swordsman. Fighter knockback multiplier was 2. HUD showed the secret upgrade and one life; death ended the run; scene reload removed the secret upgrade and restored 100 health/three lives. |
| Reload, upgrades, and respawn | Pass | Ten Ranger shots emptied the magazine and blocked firing during reload; refill occurred after 5.017 seconds. Upgrading during a second reload canceled it; 12 upgraded shots consumed no ammo. Fighter base damage was 30; upgrading reduced cooldown and doubled its knockback multiplier. Death respawned at the start, checkpoint contact changed respawn, falls killed even while invincible, zero lives caused Game Over, and reloading the scene reset health/lives. |

## Acceptance checklist status

IDs refer to [TESTING.md](TESTING.md). **Partial** means the observed portion passed while some required actions remain untested; it does not mean the whole acceptance case passed.

| ID | Status | Remaining verification |
| --- | --- | --- |
| 1 | Partial | Actual mouse and keyboard navigation, including focus and returning from every submenu. |
| 2 | Partial | Independent menu-started runs and visual art/HUD review for all three classes. |
| 3 | Partial | Actual A/D, arrow, Space, and J input responsiveness. |
| 4 | Partial | Controlled left/right wall falls passed; normal land-and-jump behavior in a human run remains. |
| 5 | Not tested | Coyote time, jump buffering boundaries, and prevention of repeated midair jumps. |
| 6 | Pass | Controlled distant/vertical separation, windup dodge, and valid close hit verified. |
| 7 | Partial | Melee cover, bullet near miss, and direct bullet hit passed; ranged cover needs its own check. |
| 8 | Partial | First hazard per level damaged correctly; all hazard edges, placement, and repeated-contact invincibility remain. |
| 9 | Pass | Ten rounds, blocked firing, five-second refill, and 20-damage pellets verified. |
| 10 | Partial | Canceled reload, unlimited ammo, and stronger knockback passed; shot cadence and maximum travel distance remain. |
| 11 | Partial | Damage/cooldown/knockback values passed; physical punch hit and upgraded impulse comparison remain. |
| 12 | Partial | Both crescent directions passed; melee reach and same-swing double-hit prevention remain. |
| 13 | Not tested | Death animation, retained corpse, movement and shot passage. |
| 14 | Pass | Start and checkpoint respawn, life cost, and health restoration verified in MainLevel. |
| 15 | Partial | Invincible fall death, zero-life Game Over, and scene-reset state passed; actual Retry button remains. |
| 16 | Not tested | Ordered completion, next-level unlocks, and retention of an earlier perfect clear. |
| 17 | Not tested | Full coin collection and secret unlock through actual level finishes. |
| 18 | Partial | Pause, health/lives, and resumed time passed; preservation of an existing regular upgrade remains. |
| 19 | Partial | All class secret damage values, HUD, death and reset passed; actual Restart button remains. |
| 20 | Partial | Music transitions, Coin playback, non-silent clips, and manager count passed; listening to every event remains. |
| 21 | Partial | Runtime mute and slider presence passed; persistence across application restart remains. |
| 22 | Partial | Controlled lessons, skip, replay helper, and no tutorial on later scenes passed; replay through the pause-menu button remains. |
| 23 | Not tested | Fresh standalone build/extraction and end-to-end Windows/Mac device testing. |

## Remaining work and session cleanup

All 12 class/course combinations in the complete-playthrough matrix in TESTING.md remain **Pending**. No uninterrupted course traversal, all-coins reachability pass, difficulty judgment, Mac run, or fresh standalone Windows run was completed in this session. No game defect was observed in the executed checks; untested areas are not certified as working.

Play Mode was stopped and temporary Editor auto-ticking was turned off. No gameplay code or scene files were saved by this test session. Tutorial skip/replay controls were exercised against the existing local profile, so this is not evidence of first-install onboarding. Use a separate fresh profile for the remaining first-time progression checks.
