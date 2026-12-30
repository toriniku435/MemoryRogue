# Sound

Detail doc for the game's sound (the ids are `Foundation/Sound/`, the BGM and volumes `PackageImpl/SoundPlayback/`), imported from the root `CLAUDE.md`. What the sound should *be* is in @docs/tone-and-manner.md ("Sound"); this file is where it comes from and how it is wired.

## Where the sounds come from

**The game plays Asset Store sounds**, BGM and effects alike, from `Assets/@Temp/` (not in git; see the table under "Art, fonts and copyright" in the root doc). Which clip an id plays is set in `SoundLibrary`.

**The generated placeholders used before them were removed on 2026-10-03**, and `Assets/Audio/` with them. The scripts that wrote them (`SoundSource/`) are kept on the developer's machine only (git-ignored since 2026-12-30) and can write them again. Each sound is synthesised by Python (`numpy` only) and written to a **fixed file name**:

```powershell
pip install -r SoundSource/requirements.txt
python SoundSource/build.py            # everything
python SoundSource/build.py sfx        # effects only
python SoundSource/build.py music      # BGM only (takes ~20 s)
```

| File | What |
| --- | --- |
| `SoundSource/synth.py` | the parts: square / triangle / saw / supersaw / noise, envelopes, FFT low/high-pass, a time-varying low-pass for short sounds, echo, a small reverb, bitcrush, WAV writer |
| `SoundSource/sfx.py` | one function per effect; `SOUNDS` maps a key to it and writes `Assets/Audio/SE/se_<key>.wav` |
| `SoundSource/music.py` | one function per track; `SONGS` → `Assets/Audio/BGM/bgm_<key>.wav` |

The keys are the `SeId` / `BgmId` member names in snake case (`CardSelect` → `se_card_select.wav`).

**The generated BGM** is built from a 4-bar chord loop plus pad, bass, arpeggio, drums and a lead. The melody is generated from the chords with a fixed seed: chord tones on strong beats, scale tones between them, as phrases A B A B′ (B′ lands on the tonic). The render has a 3-second tail, which is added back onto the start before cutting to the loop length, so the reverb carries across the loop point. Nothing is sampled or quoted from existing music.

| Track | Tempo, key | Feel |
| --- | --- | --- |
| `bgm_title` | 100, A minor | dreamy pad, chip arpeggio, lead only in the second half |
| `bgm_map` | 92, D dorian | exploring: bell melody, light beat |
| `bgm_battle` | 150, D major (I–V–vi–IV), 32 bars | trance-leaning and bright. Verse (rolling 16th bass, 16th arpeggio, lead) → verse with soft claps and off-beat stabs → build-up (held bass, a quiet snare roll from quarters to 16ths, noise riser, the kick drops out, a half-beat of silence) → drop (one crash, supersaw off-beat stabs pumping with the kick via `sidechain`, lead an octave up doubled by a saw). The drums stay an accompaniment |
| `bgm_deck_edit` | 88, C major | calm work: maj7 pad, slow triangle arpeggio. It and `bgm_shop` have no `BgmId` any more, since deck editing and the market became windows on the map |
| `bgm_shop` | 116, F major | bouncy root–fifth bass, claps, bright lead |

`BgmId.BossBattle` (boss battles) has no generated track.

**Import settings** come from `Editor/AudioImportPostprocessor.cs` on first import only (like the art): SE decompress on load (ADPCM), BGM streams as Vorbis. Changing that file does nothing for clips already imported — call `AudioImportPostprocessor.Apply` on their importer from a `script run`.

## Playing sound: `SoundPlayer` only

Playback is split into a package and this game's part (2026-12-06; it was one facility, `Common/Audio/`, until then):

- **`Packages/com.toristudio.soundplayback/` (`ToriStudio.SoundPlayback`), the package.** It knows no `SeId` / `BgmId` and no settings.
  - `Runtime/` (`ToriStudio.SoundPlayback.Runtime`): `SoundPlaybackFacade`, the thin front door (`Initialize(ISoundBackend)`, `PlaySe` / `StopSe` / `PlayBgm` / `SetVolume`, `Dispose`; it does nothing before `Initialize`), and its internal `Service/SoundPlaybackService`, which holds the rules that do not depend on how sound is made: asking for the track already playing does nothing, empty ids are ignored, and a category's volume (`SoundCategory.Bgm` / `Se`, clamped to 0–1) is passed on only when it changes.
  - **`ISoundBackend` is cut at "play this id"** (`PlaySe(id)`, `StopSe(id)`, `PlayBgm(id or null)`, `SetVolume(category, volume)`), not at "play this clip on this voice". Layering, pitch jitter, the retrigger guard and the BGM crossfade are the backend's, because with CRI ADX they are authored in the cue, and ids are strings so a CRI backend can use cue names as they are. Nothing implements it for CRI yet; expect the interface to need small changes when one is written.
  - `UnityAudio/` (`ToriStudio.SoundPlayback.UnityAudio`): the AudioSource backend below, `SoundLibrary`, and **`ISoundClipLoader`**, where the clips come from. Effects must sound the instant they are asked for, so the loader reads them all up front (`PreloadSeAsync`) and hands them out synchronously (`TryFindSe` → `SeSound`, a struct so a hover allocates nothing); BGM is loaded per switch (`LoadBgmAsync` → `BgmSound`, null when missing), and every load that returned a track is paired with exactly one `ReleaseBgm`, after its crossfade out (or at once, if the next switch came before it arrived). The default `SoundLibraryClipLoader` reads `SoundLibrary`'s direct references, so everything returns at once and releasing does nothing; an Addressables loader would be the game's own class passed to `AudioSourceSoundBackend.Initialize(loader)`.
  - Its EditMode tests (`ToriStudio.SoundPlayback.Tests.EditMode`, through `InternalsVisibleTo`): the service's rules with a fake backend, `SoundLibrary`'s lookup and the default loader, and the backend's load / release order with a fake loader.
- **`Foundation/Sound/`, this game's ids**: `SeId`, `BgmId`, `SoundUsageAttribute`, `SeIdExtensions` (plays a `SeId` on the package's `ISePlayer`) and `SoundIdNames` (each id's member name, which is what the package gets, from a table built once, so playing allocates no string; `SoundIdNamesTests`). It is in `Foundation/` because the rules name ids too (`StageData._bgm`).
- **`PackageImpl/SoundPlayback/`, this game's part of the package**: `SoundPlayer`, the BGM and the volumes. It is above the rules because it reads the settings through `LocalDataFacade`. **The package never reads the settings**: `SoundPlayer.ApplyVolumeSettings()` passes `GameSettings`'s volumes on, at boot and from `EndVolumePreview` (every options window calls it when it closes, after Apply has written the settings); `PreviewVolumes` passes the slider values without touching the settings. Anything else that changes the saved volumes has to call `ApplyVolumeSettings`.
- `SoundLibraryEditor` (the enum-driven Inspector, with its AudioSource preview) and `AudioImportPostprocessor` stay in the game's `Editor/`, since both follow this game's ids and folders.


- **Two ways in, both registered in the root scope.** Effects go through the package's `ISePlayer` (string ids, implemented by `SoundPlaybackFacade`, registered by the framework's `RootLifetimeScope`); the game plays its `SeId`s on it with `SeIdExtensions` (`SePlayer.PlaySe(SeId.Click)`, the name taken from a table built once). BGM and volumes go through `SoundPlayer`. Views and presenters only play effects, through `ISePlayer`: a view's `ManagedComponentBase.SePlayer` (and `CommonButton`'s) is injected before it is initialized, a presenter takes it by constructor. BGM and volumes (`PlayBgm`, `ApplyVolumeSettings`, `PreviewVolumes` / `EndVolumePreview`) are for the scene entries' base (`GameSceneEntryBase`), the boot and the options window, which take `SoundPlayer` itself. A component nobody injected (an EditMode test's) holds the package's `NullSePlayer` and plays nothing. (Until 2026-12-10 this was a static `AudioUseCase`, and `SoundPlaybackFacade` had a static `Instance`.)
- `AudioSourceSoundBackend` is the `DontDestroyOnLoad` object behind it, on the `SoundPlayer` child of `GameBoot`'s prefab (see "Boot" in the root doc; the component was the game's `SoundPlayer` until 2026-12-06 and kept its script GUID, so the prefab's references survived). It holds `ScriptableObjects/SoundLibrary.asset`, keeps ten effect voices round-robin, and two BGM sources for a crossfade (`_bgmCrossfade`, 0.8 s). The same effect is not restarted within `_seMinInterval` (0.04 s), so a sweep of hovers does not pile up. Both settings moved from `SoundLibrary` to the component on 2026-12-06, with the same values.
- `SoundLibrary` maps each id to a clip, a volume and (for effects) a small pitch jitter; it also holds the master SE / BGM volumes. **Every sound is set in this one asset.**
  - **Rows are keyed by the enum member's name**, not its number, so adding an id in the middle of `SeId` / `BgmId` cannot shift the assignments. (`CommonButton`, `WindowTransition`, `StageData._bgm` and the like still store the id as a number, so add new ids at the end anyway.)
  - **Its Inspector** (`Editor/SoundLibraryEditor.cs`) lists every id (except `None`) in enum order, with its usage label, clip, volume, pitch jitter and a ▶ preview button that plays in Edit mode at the asset's own volume. An id with no clip is red; giving it a clip adds its row. Rows whose name is not in the enum, or that repeat a name, are listed in a warning with a button that removes them.
  - **A second, layered sound** per effect (`Clip2`, `Volume2`, `Delay2`): when set, the backend plays it on a second voice together with the first, with the same pitch jitter, `Delay2` seconds later (`AudioSource.PlayDelayed`). `StopSe` stops both, and the 0.04 s retrigger guard is per id, so the two never drift apart. A layered effect uses two of the ten voices. The ▶ preview plays both.
  - **Preview on pick.** With **選んだら試聴** on (a toggle at the top, kept per machine in `EditorPrefs`), choosing a sound for 音 or 音 2 — in the asset picker, by drag-and-drop, anywhere — plays that sound alone at its row's volume; choosing None stops it. The row last picked or previewed can be replayed with its layer (音 2 and the delay) by the shortcut **A** (`MemoryRogue/SoundLibrary 重ねて試聴`, rebindable in Edit > Shortcuts). It only works while the Inspector or the asset picker has focus, and not while typing in a text field (such as the picker's search box); the A bindings of Timeline, Animation, the Curve Editor and the Scene view are window-specific and win there.
  - **Usage labels** are `[SoundUsage("…")]` on each enum member (`SoundUsageAttribute`). Write one when adding an id.
  - `SoundLibraryTests` (EditMode) fails on an id with no clip, a row with an unknown or repeated name, or an id without a usage label — all of which would otherwise only show as silence.
- **BGM comes with the transition data** (`GameSceneTransitionData.Bgm`, set by each data type's constructor: Title, Ending and Result play `Title`, Map `Map`). Every scene's entry base (`GameSceneEntryBase.OnEntered`) asks `SoundPlayer` for it after the scene's `OnEnterAsync`; asking for the track already playing does nothing, so going back and forth between scenes with the same track does not restart it.
  - **The battle's track comes from the stage.** `StageData._bgm` (default `Battle`; Episode 1's Stage 10, the Ransomware boss, is `BossBattle`) rides on `StagePlan.Bgm` into `BattleSceneTransitionData`, the one data type whose caller passes the track (`BattleStandaloneData._bgm` when played on its own). A challenge's random stages always play `Battle`. The track is chosen once, from the data, before it is played. Playing the default first and switching a frame later would cut off the previous scene's track mid-crossfade.

**Stopping a sound.** `ISePlayer.StopSe(id)` stops every voice playing that effect. Only long effects need it (the chip install's charge), so a skipped sequence does not leave it running.

## Where each sound comes from

The rule: a view plays the sound of **raw input** it receives; a presenter plays the sound of an **outcome** it decides.

| Sound | Played by |
| --- | --- |
| button hover / click, `Error` when a disabled button is pressed | `CommonButton` itself (`_hoverSe`, `_clickSe`, editable in the Inspector through `Editor/CommonButtonEditor.cs`). Buttons with a role are set by name: Execute / OK / Save / Buy / Campaign → `Confirm`, Cancel / Back → `Cancel`, deck edit + / − → `MemoryWrite` / `CardReturn` |
| window open / close | `WindowTransition` (`_openSe`, `_closeSe`) — every window, so it stays unified |
| scene change glitch | `GlitchSceneTransitionEffect` when a transition starts |
| hand card selected (`CardSelect`), unplayable card inspected (`Hover`), refused click (`Error`), selection cancelled by an empty click (`Cancel`) | `BattleCardHandPilePresenter` |
| card written to memory (`MemoryWrite`), taken back (`CardReturn`), executed (`CardExecute`) | `BattleExecutionQueuePresenter`, from the same place it picks the card's exit animation |
| an enemy summoned (`MemoryWrite`) | `EnemySlotPresenter` (BattleScene), when the view appears |
| an enemy using a command (`EnemyAction`, a gritty descending buzz — different from the player's `CardExecute`) | `BattleActionPresenter`, on `CurrentActionModel.ActionStarted` (`Shared/`) when the user is not the player |
| a unit losing HP (`Hit`; `VirusTick` when the type is `TakePoisonDamage`, i.e. virus and worm ticks), gaining HP (`Heal`, also regeneration) | `UnitPresenter`, with the floating number |
| a status effect applied or stacked (`StatusApply`; not block, which has its own) | `UnitPresenter`, with the floating effect name |
| block gained or stacked (`BlockGain`), absorbing a hit with some left (`BlockAbsorb`), breaking at 0 (`BlockBreak`) | `BattleBlockBarrierView`, from the same place it picks the barrier's animation |
| a list card clicked (`CardSelect`) | `DeckEditCardView`, `CardPackView` |
| confirm dialog background click (`Cancel`) | `ConfirmDialogView` (the buttons sound on their own) |
| chip install: a rising charge while it loads (`PackOpenCharge`, 1.9 s, cut with `StopSe` when the chip is released or the sequence is skipped), a sting on each colour promotion (`PackOpenPromote` for Rare, `PackOpenPromoteEpic` for Epic) | `PackOpeningView` |
| each command flipping (`CardFlip`, a noise-only shaka swish with no pitched blip), skipping the unpack sequence (`Click`) | `PackOpeningWindowView` |
| stage reward fanfare (`Reward`), defeat Backup Boost (`BackupBoost`), skipping it (`Click`) | `StageRewardView` |
| rank decode (`RankReveal`), lock-in (`Confirm`, or `Reward` for A and above), result rows sliding in (`TokenTick`) | `ResultView` |
| each step of a token count-up (`TokenTick`) | `TokenCounterView` (`_tickSe`) — the reward window and the map's token display |

## Known gaps

- The moment a battle is decided has no sound of its own (only the toast shows it); the reward window plays its own after the way back.
- Without `Assets/@Temp/` (a fresh clone), `SoundLibrary`'s clips are missing and the game is silent.
