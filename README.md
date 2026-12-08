# Pixel Hive

A hyper-casual pixel-art puzzle for Android, built in **Unity 6 (6000.2)**.
Tap crates of bees. Each bee flies up, grabs one pixel of its crate's colour and carries it to the hive.
Clear the whole picture without clogging your waiting slots.

> Reference: the "ants eat pixel art" genre (e.g. *Pixel Hunt*). Same core rules, original theme, art and
> code, plus a few design improvements listed below.

![Levels](Docs/levels_preview.png)

---

## Play it

| | |
|---|---|
| **Open** | Unity Hub → *Add project from disk* → this folder (Unity **6000.2.x**, Android Build Support installed). |
| **Run** | Open `Assets/Scenes/Main.unity` and press **Play**. |
| **Build APK** | Menu **Pixel Hive → Build Android APK** → `Builds/PixelHive.apk`. |
| **Validate levels** | Menu **Pixel Hive → Validate All Levels** (runs the solver on all 30). |
| **Tests** | *Window → General → Test Runner → EditMode → Run All*. |
| **Demo** | Main menu → *Settings → Demo: unlock all levels* to jump anywhere via *Levels*. |

## Look & feel
- **Art:** glossy 3D buttons, 20 icons, crates, slots, honey-wood frames, a bee with flapping wings, the hive,
  clouds, hills, soil and honeycomb. UI frames are 9-sliced and tinted in code, so one sprite serves every colour.
  UI font: *Lilita One* (SIL Open Font License).
- **Bees march like ants:** out of their slot, up the side of the frame in a conga line, into the eaten cave, and
  back down to the hive, at an unhurried pace you can follow.
- **Juice:** squishy buttons, crates dropping in at level start, dust puffs, pixel crumbs, hive sparkles, crate
  bursts, a light sweep over the finished picture, confetti, and 1–3 stars (fewer when boosters are used).
- **Audio:** a looping 8-bar chiptune track plus short effects. Delivery chimes climb a pentatonic scale as the
  picture empties. Music, sound and haptics toggle separately.

---

## Rules

1. The box grid has **5 columns**. Only the **front** crate of a column can be tapped.
2. A tapped crate moves to the first free **slot** (5 by default; slots never compact).
3. Each slotted crate sends bees one at a time. A bee can only take a pixel of its colour that is **exposed**:
   either in the bottom row, or touching a cell that's already been eaten. The picture erodes upward from the bottom,
   so outlines wall off the colours inside them.
4. A crate with no reachable pixel **waits** in its slot (dims and snores "zzz") and resumes on its own when
   another crate exposes its colour.
5. **Win**: every pixel eaten. **Lose**: all slots hold crates that can't reach any pixel ("Hive is full!").
6. **Mystery crates** ("?") reveal their colour when they reach the front.

### Boosters (introduced one at a time)
| Booster | Unlocks | Effect |
|---|---|---|
| Add Slot | Lv 3 | +1 slot for this level (also offered as "continue" on the lose screen) |
| Speed | Lv 4 | Bees fly 2.2× faster for 60 s (real-time, carries across levels) |
| Free Pick | Lv 6 | Shows **every** crate in every column. Take any one (no charge if cancelled) |
| Shuffle | Lv 8 | Re-deals the grid. **Solver-checked so it never deals an unwinnable layout** |

You start with 2 of each, and every win awards +1 of a rotating unlocked booster.

---

## Architecture

```
Assets/
  Scenes/Main.unity          Camera, EventSystem, Canvas (Backdrop + SafeArea) and the App object
  Data/                      ScriptableObjects wired into the App
    ArtLibrary.asset           every sprite / texture / font the code uses
    AudioLibrary.asset         music + effects, volumes
    GameConfig.asset           tuning: bee speed, dispatch spacing, hold-to-preview, booster unlocks/durations
    PrefabLibrary.asset        prefab references
  Prefabs/
    UI/        Button, Popup, Slot
    Gameplay/  Bee, Crate, Particle, Cloud
  Art/
    UI/ Icons/ Characters/ FX/ Environment/ Fonts/
    Atlases/   UI.spriteatlasv2, Gameplay.spriteatlasv2   (bees + particles batch into one draw call)
  Audio/       Music/, SFX/
  Resources/Levels/level_01..30.json
  Scripts/
    Core/      PixelHive.Core.asmdef   (noEngineReferences: pure C#, no UnityEngine)
      LevelData.cs        serialisable level (JSON)
      Board.cs            picture + exposure rule, incremental per-colour exposed sets
      GameState.cs        columns, slots, dispatch, win/lose, boosters' rule side, events
      Solver.cs           DFS + memo over taps, move-ordering heuristic, greedy win-rate probe
      LevelGenerator.cs   builds solvable box layouts for a picture to a target difficulty
    Game/      PixelHive.Game.asmdef   (Unity presentation)
      App.cs              scene entry point: data assets, stage fitting, screen switching
      GameController.cs   presenter: drives GameState in real time, maps events -> views
      GameLayout.cs       vertical layout from the safe-area size
      BoardView.cs        the puzzle picture rendered into ONE texture + highlight overlay
      HudView, SlotsView, GridView, BoosterBar, FeedbackView, BoxView, Bee, Swarm, JuicyButton, PopupShell
      Popups.cs           victory / defeat / settings / free pick / gallery / level select
      Fx.cs               pooled UI particle system (bursts, confetti)
      Sfx.cs, Haptics.cs, Perf.cs, Progress.cs, Tween.cs, Ui.cs, Art.cs
      Data/               ArtLibrary, AudioLibrary, GameConfig, PrefabLibrary (ScriptableObject types)
  Editor/      PixelHive.Editor.asmdef  (import rules for art/audio, Build APK, Validate Levels)
  Tests/Editor PixelHive.Tests.asmdef   (NUnit edit-mode tests of the rules + all levels solvable)
Tools/levelgen/   art.py (pictures) -> GenCli.cs (uses Core) -> level JSON + report
```

**Why this split**
- **Rules know nothing about Unity.** `GameState` is a plain C# object with events. The same code runs the game in
  real time, runs the solver thousands of times a second, runs the offline level generator (as a CLI) and runs
  in unit tests. Because the generator and the game share one implementation of the rules, a level the
  generator calls solvable really is solvable in the game.
- **One-way data flow.** Input → `GameController` → `GameState` method → `GameState` event → view update.
  Views never mutate rules; the model never touches views.
- **Real time vs. logic.** A pixel is removed from the *model* when a bee is dispatched (deterministic, so the
  solver and the game agree) and from the *screen* when that bee arrives (looks right).
- **Assemblies** keep compile times short and enforce the dependency direction (Core ← Game ← Editor/Tests).

## Responsive on any screen
- **Fixed-aspect stage.** Every screen is laid out once on a 1080x1920 stage. `App` scales the stage uniformly to the
  largest size that fits the device **safe area** (notches, rounded corners) and centres it, so the game keeps the
  same proportions and layout on any phone, tablet or resolution.
- The canvas uses *Expand* matching; the space around the stage (tall phones, tablets, landscape windows) is filled
  by full-screen **backdrop** scenery that lines up with the stage, so there are no black bars.
- Popup dims cover the entire display.
- Resolution / safe-area changes at runtime (foldables, split screen, the editor Game view) refit the stage and
  rebuild the scenery without restarting the level.
- Android: IL2CPP, ARMv7 + ARM64 (old 32-bit and modern 64-bit phones), Android 7.0+ (API 24),
  Optimized Frame Pacing, 60 fps with vSync off.
- **Adaptive quality** (`Perf.cs`): devices under 3 GB RAM or with 4 or fewer cores start in *Lite* mode, and any device
  drops into Lite automatically after two 3-second windows below 45 fps. Lite halves particles, freezes the
  decorative clouds and lowers the board upload rate. Gameplay is identical.
- **Haptics** (`Haptics.cs`): 8–14 ms taps through Android's `VibrationEffect` (reused objects, one JNI call per tap)
  on button presses and when bees reach the hive (rate-limited). Toggle in Settings.

## Performance notes
- **Exposure is incremental.** Taking a pixel updates at most 4 neighbours in per-colour `HashSet`s, so
  "can this crate move?" is O(1) and picking a target is O(exposed pixels of that colour). The board is never scanned.
- **One texture for the picture** (each cell is an 8–12 px bevelled block, smaller on big boards). A 48×48 board is
  1 draw call instead of 2,304 UI images. An eaten pixel writes only its own block; GPU uploads are batched
  to at most 30 per second.
- **One atlas for everything drawn in bulk.** Bee body, wings, cargo and all particle shapes share a single
  texture, so uGUI batches a whole swarm into one draw call.
- **Pooled bees** on a free-list stack (O(1) get/return, 24 prewarmed). Callbacks go through `IBeeListener`
  instead of lambdas, so a flight allocates nothing.
- **No per-frame string or PlayerPrefs churn.** Counters use a cached int→string table. Progress is cached in memory
  and the booster bar redraws on a `Changed` event; the speed timer text updates once per second.
- **Off-main-thread solving.** Shuffle validates candidate deals with the solver on a `Task` against a cloned
  state (Core is engine-free, so this is safe), so bees keep flying while it thinks.
- Box views animate only when their target changes; sleeping-crate animation is the only per-box `Update`,
  and it's disabled when awake.
- **Sub-canvases for moving things.** Bees and particles live on their own nested canvases, so their per-frame
  movement only re-batches those canvases. The static UI (board, tray, buttons) is never rebuilt.
- **Particles** use one pooled layer with structure-of-arrays state, a ring buffer and a single `Update`, so there
  are zero allocations per burst.
- Import rules (`ArtImportRules.cs`) keep every texture uncompressed and mip-free, and every effect PCM and decompressed on load,
  so nothing is decoded during play.

## Level design pipeline
1. `Tools/levelgen/art.py`: 30 original pixel drawings (ASCII) composed onto patterned backgrounds. From level 3
   pictures are rendered at 2x (24x24 up to 48x48 cells) for finer, more numerous pixels.
   `export_art.py` writes them out and renders `Docs/levels_preview.png`.
2. `GenCli.cs` (compiled against `Assets/Scripts/Core`) for each picture:
   - **simulates eating it** colour by colour to produce a sequence of crates that's always feedable;
   - **merges** some same-colour crates (crates that must wait in a slot = slot pressure);
   - **perturbs the order** by a disorder amount and deals it into 5 columns;
   - keeps only layouts the **solver wins with 5 slots**, and of those picks the one whose **noisy-greedy win
     rate** is closest to that level's target (0.85 × 0.85^(n−3): each level ~15% harder than the last);
   - re-measures every level with 400 games and **orders levels by difficulty**, so the curve rises at every step.
3. Output: `Assets/Resources/Levels/level_XX.json`, plus `Tools/levelgen/out/report.md` with the size, colours, crates,
   mystery count, measured win rate and solver effort per level.

Regenerate:
```bash
python3 Tools/levelgen/export_art.py
mcs -out:gen.exe Tools/levelgen/GenCli.cs Assets/Scripts/Core/*.cs && mono gen.exe Tools/levelgen/out Assets/Resources/Levels
```

## Design changes vs. the reference game
- **Hold to preview.** Press and hold any crate to highlight exactly which pixels its bees can reach now, with a
  "reachable / needed" readout. The reference game makes you guess, and most losses come from slotting a
  colour that isn't exposed yet.
- **Sleeping crates.** A crate that's waiting dims and shows "zzz", so you can see which slot is clogged.
- **Fair Shuffle.** Every shuffle is solver-checked, so a booster can never make the level impossible.
- **Free Pick isn't charged on cancel.**
- **Gradual onboarding.** Rules are taught one per level and boosters are introduced one at a time.
  Difficulty is measured, not guessed: every level has a target win rate and is harder than the one before.

See [Docs/DESIGN.md](Docs/DESIGN.md) for the teardown of the reference game and more design notes.

## Author
**Priyanshu** · [github.com/rpriyanshu](https://github.com/rpriyanshu)
