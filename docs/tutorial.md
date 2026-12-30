# Tutorial

Detail doc for the campaign's first-time tutorial and the package behind it (`Packages/com.toristudio.tutorials/`, namespace `ToriStudio.Tutorials`; this game's side in `Common/_PackageImpl/Tutorials/`), imported from the root `CLAUDE.md`. Read @docs/map-scene.md and @docs/battle-scene.md for the screens it runs on.

## The flow

1. **Title → map.** Starting a *new* campaign (Episode 1, with no save or after discarding one) loads the map with `MapTutorialEntry.AskTutorial`. The map sees it, holds back the First Build and, once the scene-transition cover has lifted and the episode's opening conversation has been read (see "Conversations" in @docs/map-scene.md), asks 「チュートリアルを見ますか？」 through its shared `ConfirmDialog` (`MapScene/Tutorial/Presenters/TutorialPromptPresenter`; Watch / No thanks; a background click does nothing (`cancelOnBackground: false`), so a stray tap cannot answer it). **Watch** starts the map tutorial right there (`MapTutorialModel.StartMapWalkthrough`); **No thanks** (`Decline`) runs the First Build right there (open the chips, build the deck, save, show the chips). Quitting before answering leaves no save, so the next new campaign asks again. **Once the tutorial has been watched** (Watch here, or the map's replay button; `GameSettings.HasSeenTutorial`, saved in `settings.json`), later new campaigns skip the question and go straight to the First Build (`MapTutorialUseCase.AskOrSkip`); it can still be replayed from the map. Deleting user data on the title's Options resets it.
2. **Map.** While `MapTutorialModel.IsInMapWalkthrough`, `MapArrivalUseCase` skips the First Build and does not save, and plays `CampaignTutorialData.MapSequence`: the rooms, the depth, Enemy Info, Connect, Command Build, tokens, Market, Upgrade and the replay button, one bubble each. The last step loads the practice battle, which returns through `ReturnFromPracticeBattle`: `CampaignTutorialData`'s fixed deck and enemy, `shuffleDeck: false`, and `tutorial: BattleSequence`, which the data carries as its id (`TutorialId`); the battle finds it again in `TutorialCatalog`.
3. **Battle.** The deck is drawn in its listed order, so the script knows each hand. Turn 1 draws Attack, Block, Regeneration, Strong Attack and Heal. The player loads Attack, Block and Regeneration; Strong Attack is then out of memory; then Execute. The Training Trojan attacks and plants a virus. Turn 2 covers the lasting effects (virus and regeneration), the archive and the draw, then Heal and Mining and Execute, then the purge pile. After that the battle is free.
4. **Back on the map.** The `BattleResult` in `MapSceneTransitionData` is **ignored** when the map is entered with `AfterPracticeBattle`: no reward, no progress, no Backup Boost, so losing the practice is fine. The tutorial is over, and the campaign starts as usual with the First Build.

- **Skipping.** The Skip button (top-right) first asks チュートリアルをスキップしますか？ (スキップする / 戻る) through the scene's shared `ConfirmDialog`; while it asks, the overlay steps aside (`TutorialOverlayView.SetSuspended`) so the dialog can be clicked, and 戻る brings it back on the same step. Confirmed on the map, the map reloads without the tutorial (so the First Build happens). Confirmed in the practice battle (the dialog adds 練習の戦闘を終えて、マップに戻ります), the battle ends at once and returns to the map, which ignores the battle as usual and finishes the tutorial; played standalone (no return scene) the battle simply continues. Scenes pass the question to `TutorialFacade.Play(steps, onEnded, confirmSkip)`; without `confirmSkip` Skip ends at once.
- **Quitting midway** leaves nothing behind: where the tutorial stands is only in the transition data, never in the run or a file, and no campaign save exists yet before the First Build, so the next new campaign asks again and starts from the beginning.
- **Replay.** The map's **チュートリアル** button (top-left, `MapTutorialButtonPresenter`) first asks チュートリアルを最初から見ますか？ (見る / 戻る), then reloads the map with `MapTutorialEntry.MapWalkthrough`, running the whole tutorial again. A campaign in progress is untouched, since the tutorial saves nothing and its battle result is ignored.
- **Asking once, through a shared dialog.** One-off questions go through the scene's `WindowHandler<ConfirmShowData>` (`Common/_PackageImpl/WindowHosting/`): `Show(new ConfirmShowData(message, detail, ok, cancel, onOk, onCancel))` answers only through that data's callbacks, since the same dialog serves other presenters (Stage Start, Unit Upgrade, Command Build). While another question is open it asks nothing, so the skip checks `IsOpen` first and counts that as not skipped.

## Built to change

| Change | Where |
| --- | --- |
| Wording | the `TutorialText` table, keyed by each step's `_textKey` (`GameTutorialTextSource`) |
| Add, remove or reorder a step | the sequence assets `Assets/ScriptableObjects/Tutorial/MapTutorial.asset` / `BattleTutorial.asset` (`TutorialSequence`: `TutorialStep[]`) |
| Move or rebuild a UI element | nothing, as long as the new object keeps its `TutorialAnchor` with the same `_anchorId`; the overlay reads the anchor's current rect every frame |
| The practice battle | `CampaignTutorial.asset` (`CampaignTutorialData`: deck in draw order, enemies, player HP / start HP / memory). The battle steps are written against the deck order, so review them together. The steps themselves are `CampaignTutorialData`'s `MapSequence` / `BattleSequence` |
| New kinds of "wait until…" | a name in `TutorialEventNames` and a raise where it happens (in the scene's tutorial service, never in the game logic) |

**A step** (`TutorialStep`) is:

- **An anchor id**: a scene `TutorialAnchor`, or a dynamic id `Prefix:Name` that a scene resolves at runtime.
- **A text key.** Empty means a wait-only step: nothing is shown and input is free, e.g. while commands execute.
- **A bubble side**: `Auto` picks below → above → right → left.
- **How it advances:**
  - `Click`: a click anywhere continues, the bubble itself included (it has its own `ClickArea`, since it sits in front of the full-screen catcher), and the screen underneath cannot be touched.
  - `Event` with an event name: only the highlighted element can be used, and the step continues when that event is raised.

**Pieces.** The running of a tutorial is the `ToriStudio.Tutorials` package; how it looks and what it says are this game's (`Common/_PackageImpl/Tutorials/`, namespace `ToriStudio.MemoryRogue.Common.PackageImpl.Tutorials`), handed to the package at boot.

- **Where the tutorial stands travels with the map's transition data**, not with the run: `MapSceneTransitionData.Tutorial` (`MapTutorialEntry`: `None` / `AskTutorial` / `MapWalkthrough` / `AfterPracticeBattle`). The title's new story enters with `AskTutorial`; the replay button and nothing else reloads the map with `MapWalkthrough`; the practice battle returns through `MapStageTransitionUseCase.ReturnFromPracticeBattle`, which enters with `AfterPracticeBattle` (its result is not used, and the tutorial is over). Every other way in (a resumed run, a challenge, a normal battle, a skipped walkthrough) is `None`. While on the map, `MapTutorialModel` (`MapScene/Tutorial/Models/`, built by `MapTutorialFacade`, which hands out `IsInMapWalkthrough`; its `State` a `MapTutorialState`: `None` / `Asking` / `MapWalkthrough`) starts from that entry and changes only through `Decline` and `StartMapWalkthrough` (watching starts the walkthrough in place); `MapRunUseCase` does not save and the debug stage clear refuses while `IsInMapWalkthrough`. Nothing is saved during the tutorial, and nothing of it is stored anywhere, so quitting at any point starts it over with the next new story.
- **Sequences are master data.** `TutorialSequence` is `IMasterData` (its id is the asset name) and every sequence is in `Assets/ScriptableObjects/TutorialCatalog.asset`, on `GameBoot.prefab`'s `_masterDataCatalogs` (`MasterDataCatalogTests` checks none is missing). The map plays its own `CampaignTutorialData.MapSequence`; the battle gets `BattleSceneTransitionData.TutorialId` and finds the sequence in the catalog. Being referenced from the resident prefab is what keeps the battle's steps loaded: holding the asset across the switch is not enough, and in a build it was freed, which on Android left the first practice battle after launch without its tutorial (2026-10-17; the Editor does not reproduce this).
- **The steps are the package's, the asset the game's.** A step is the package's `TutorialStep` (with `TutorialAdvance` and `TutorialBubbleSide`); `TutorialSequence` holds a `TutorialStep[]` as it always did, so moving the type into the package changed nothing in the saved assets (a plain `[Serializable]` class is saved by its field names, which must not change).
- **`TutorialFacade`** (the package's way in, registered in the root scope and taken by the scenes' tutorial modules through their contexts) has `Play(steps, onEnded, confirmSkip)`, `Raise(eventName)` and `RegisterAnchorResolver(prefix, resolver)`. `Play` shows the steps on the view the boot handed it and returns an `IDisposable`, which the scene disposes; disposing clears the view instead of destroying it. One sequence runs at a time: a new `Play` disposes a session left undisposed, with a warning. Inside, its internal `TutorialService` holds the session (`TutorialSession`, joining a `TutorialRunner` to the view) and the resolvers.
- **What the game hands in** (`GameBootEntryPoint.InitializeParts`): the view, `ITutorialView`, implemented by `TutorialOverlayView` (a part of `GameBoot`, `Prefabs/Boot/TutorialOverlay.prefab`), and the text, `ITutorialTextSource`, implemented by `GameTutorialTextSource` (the `TutorialText` table and two `UIText` labels; a `PresenterBase`, so a language change reaches the package as its `Changed`, and the step on screen is shown again).
- **`TutorialOverlayView`**:
  - Dims four panels around a hole over the target, with a pulsing yellow frame.
  - Places the bubble on the free side and clamps it to the screen.
  - Shows the step counter, the "click to continue" hint and Skip.
  - Is a system sheet (above every window, below the toast, never blurred; it sorts above the input lid, so a window's `blockBehindInput` never blocks it, and its own `blockBehindInput` is off). It does not wait for the scene-transition cover: the transition's system sheet is above it and hides it.
- **Anchors.** A `TutorialAnchor` (the package's component) placed in a scene registers itself; it is the one static of the package, since a component gets nothing from the container. Scenes register dynamic prefixes with `TutorialFacade.RegisterAnchorResolver`: `HandCard:<command id>` (the leftmost hand card with that id, `BattleCardPilesFacade.FindCardTransform`) and `MapRoom:Current` (`MapRouteFacade.CurrentCellTransform`).
- **`TutorialEventNames`** (the game's) holds the event names, raised through `TutorialFacade.Raise`: `CardQueued`, `ExecuteRequested`, `PlayerTurnStarted` (the draw is done and the player can act) and `EnemyTurnStarted`. In battle they are raised by `Scope/Tutorial/TutorialBattleFlow`, the practice battle's conductor, which also plays the battle's sequence: it derives from `Scope/BattleFlow` and overrides the hooks the turn calls at each moment (`OnPlayerInputReady`, `OnExecuteRequested` and `OnEnemyTurnStarted` as the turn goes on, and `OnCardQueued` when the piles report a queued command); `BattleFlow` itself and the game code know nothing about the tutorial.

**The practice enemy** is `Enemies/TutorialTrojan.asset`: 24 HP, and every turn Backdoor then a virus, via `FixedOrderEnemyCardPicker` (plays its cards in listed order, up to the max action count).

**Tests.**

- The package's `TutorialRunnerTests` and `TutorialFacadeTests` (`ToriStudio.Tutorials.Tests.EditMode`, with a fake view and text) cover how steps advance, skipping, disposing, the text following a language change and dynamic anchors.
- `TutorialDataTests` checks the assets:
  - every text key exists in every locale;
  - every event step waits for a known event;
  - wait-only steps advance by an event;
  - every scene anchor id exists in its scene file, and every dynamic prefix is a known one;
  - every `HandCard:` command is in the tutorial deck.
- The font and enemy localization tests cover the new texts and the Training Trojan.
