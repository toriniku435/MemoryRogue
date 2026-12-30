# ScreenSheet: draw order, blur and post-processing

Detail doc for `Packages/com.toristudio.screensheets/` (namespace `ToriStudio.ScreenSheets`, its Editor and tests `ToriStudio.ScreenSheets.Editor` / `.Tests.*`; the assemblies and their asmdef files are named the same way, `ToriStudio.ScreenSheets.Runtime` / `.Editor` / `.Tests.EditMode` / `.Tests.PlayMode`), imported from the root `CLAUDE.md` ("Rendering"). It replaced the per-scene three-camera stack on 2026-11-28.

## Layout (to become a package)

Since 2026-12-06 the facility sits outside `Assets/Scripts/`, laid out the way a UPM package would be, and knows nothing about the game (it used to be `Assets/Scripts/Common/ScreenSheets/`, namespace `ToriStudio.MemoryRogue.Common.ScreenSheets`, compiled into the game's assembly).

| Folder | Holds | Assembly |
| --- | --- | --- |
| `Runtime/Scripts/` | the code (`Component/`, `Registry/`, `Model/`, `Data/`, `Service/`, `Helper/`, `RendererFeature/`, `Attribute/` (`SortingLayerIdAttribute`), …) | `ToriStudio.ScreenSheets.Runtime` |
| `Runtime/Assets/` | assets the facility owns: `Shaders/DualKawaseBlur.shader`, `Renderer/UniversalRenderer.asset` (the renderer with `ScreenSheetRendererFeature`), `Prefabs/ScreenSheetCamera.prefab` | |
| `Editor/` | the settings page, the sorting-layer sync, the Inspectors | `ToriStudio.ScreenSheets.Editor` |
| `Tests/EditMode/`, `Tests/PlayMode/` | the facility's own tests (registry, draw plan, layer planner, input lid) and `ScreenSheetSetupTests`, which checks the project's setup against the facility's rules: settings, sorting-layer order, renderer, camera prefab, warm-up, and every prefab and scene **that goes into the build** (enabled Build Settings scenes, `Resources`, Preloaded Assets and their dependencies, so no folder names are assumed) | `ToriStudio.ScreenSheets.Tests.*` |

- **What stays in the project:** the settings asset (`Assets/Settings/ScreenSheetSettings.asset`), the volume profiles, the URP asset (which must list the renderer), `GameBoot.prefab` (which overrides the camera's `_systemSheets`), and the tests of how this game uses the sheets (`GameScreenSheetSetupTests`: windows, one sheet per scene held by its scope, the system sheets' order and options; `GameBootTests`). A package's assets are read-only for its user, which is why the settings live outside it.
- **`InternalsVisibleTo`.** The facility's own Editor and tests use its `internal` types (the settings, the sorting-layer table), so `Runtime/Scripts/AssemblyInfo.cs` opens them to `ToriStudio.ScreenSheets.Editor` / `.Tests.*`, and `Editor/AssemblyInfo.cs` to `ToriStudio.ScreenSheets.Tests.EditMode`. The game's code uses only public members (`ScreenSheetFacade.Initialize`, `ScreenSheet.Activate` / `Deactivate` / `Options`) and needs none. Neither do the game's tests: `GameScreenSheetSetupTests` reads a sheet's options through `SerializedObject`, and the checks that need the internals are in the facility's own `ScreenSheetSetupTests`.

## Terms

| Term | Meaning |
| --- | --- |
| **sheet** (`ScreenSheet`) | one screen unit: a scene, a window, or a system part. A marker component |
| **index** | the sheet's position among the open sheets (0 up to the settings' sheet count − 1, 15 today, the system sheets included), in the order they opened |
| **template layer** (a sheet's layer) | a sorting layer used in assets, listed back to front in `ScreenSheetSettings` (today `Back`, `BackEffect`, `Front`, `FrontEffect`) |
| **runtime layer** | `Runtime_<template>_<index>`; set only by code |
| **system sheet** | a resident part that shows above every screen (today the window close burst, the tutorial, the toast and the scene transition), listed in `ScreenSheetFacade._systemSheets`. Always the top-most sheets, so never blurred and never post-processed |

## Files

| File | Role |
| --- | --- |
| `ScreenSheet.cs` | the marker: holds its `ScreenSheetOptions`, rewrites its subtree's layers, and registers / unregisters itself (`Activate` / `Deactivate` / `ApplyTo`; a system sheet is registered by the facade through `ActivateAsSystem`). Knows nothing about windows |
| `ScreenSheetOptions.cs` | a sheet's settings (`[Serializable]`, under the Inspector headers 背面 and ポストプロセス). A new setting goes here only; the interface and the sheet do not change |
| `IScreenSheetEntry.cs` | what the registry knows of a sheet: `Options` and `OnIndexChanged(index)`. The registry depends on this interface only, so the dependency runs one way: sheet → registry |
| `ScreenSheetFacade.cs` | the facility's entry point, on the one camera (`Runtime/Assets/Prefabs/ScreenSheetCamera.prefab`, a child of `GameBoot`; it requires the `Camera` and the input lid). It builds the run-time parts (the registry, the draw plan, the services) and owns their lifetime, and bridges between them and the sheets / the feature; the boot (`GameBootEntryPoint`) calls `Initialize`. It does no per-frame work itself. The renderer feature pulls it from the camera it draws (`TryGetComponent<ScreenSheetFacade>`, so the feature asset keeps nothing). What it holds (the registry, the lid, the services) does not know it; the lid gets the camera and a `Func<int>` for its layer. `ScreenSheetFacade.Instance` is the only static the facility reads (a sheet inside a scene or window reaches it there) |
| `ScreenSheetRegistry.cs` | (held by the manager) the open sheets in order (a `List`; a sheet's position is its index), with the system sheets always on top (`RegisterSystem`) and the other sheets pushed right under them, their indices (told to each sheet through `OnIndexChanged`), removing destroyed sheets, and the input lid's layer |
| `SortingLayerRewriteHelper.cs` | a helper that does not know the registry: `Collect(root)` returns the targets (`SortingLayerTargets`: Renderers, Canvases, SortingGroups), and `Rewrite(targets, sheetIndex, layerIdMapper, bindCanvas)` rewrites them for that index with the id mapping and canvas binding it is given |
| `SortingLayerTargets.cs` | the collected targets a sheet holds |
| `ScreenSheetBinder.cs` | for prefabs instantiated later: rewrites itself on `OnEnable` |
| `ScreenSheetWarmupService.cs` | the warm-up (below), the whole first frame: points the camera at a small off-screen texture, sets that frame's plan (`RebuildForWarmup`) and the warm-up profile, then points it back and tells the facade, which only then starts the planning service |
| `ScreenSheetPlanningService.cs` | the per-frame planning: subscribes to `beginContextRendering` from `Start` until `Dispose`, and for the facade's camera rebuilds the draw plan from the registry's open sheets (their `ScreenSheetOptions` as they are), then applies post-processing for the plan's post-processing sheet. The facade hands it the camera, the registry, the plan, the layer table and the post-process service |
| `ScreenSheetDrawPlanModel.cs`, `ScreenSheetDrawPass.cs`, `ScreenSheetDrawRange.cs` | the steps to draw this frame (`ScreenSheetDrawPlanModelTests`): `ScreenSheetDrawPlanModel` (the steps before / after post-processing; `Rebuild` re-plans it in place every frame, `RebuildForWarmup` for the warm-up; read-only from outside; it reads each open sheet's `ScreenSheetOptions` directly, and is handed the post-processing layer of a sheet as a `Func` (`ScreenSheetPostProcessService.UntilLayerOf`); the tests build options by reflection), `ScreenSheetDrawPass` (one pass, before or after post-processing: the ranges to draw in order, and `BlurInsertRangeIndex`, the range before which it blurs, once at most, since blurs are not meant to stack) and `ScreenSheetDrawRange` (the sorting-layer values at both ends of one range, looked up when the plan is built from the layer values it is handed (`SortingLayerTable.RuntimeValues`; the tests pass positions as values, so the plan stays free of Unity's sorting layers); a range without values is not added) |
| `ScreenSheetInputBlocker.cs` | the input lid: one raycaster on the camera object (a component of the camera prefab; `ScreenSheetSetupTests` checks it is there) |
| `ScreenSheetSettings.cs` (`Assets/Settings/ScreenSheetSettings.asset`, in the project) | the common settings (each sheet's own are `ScreenSheetOptions`): the sheet's layers (ids and names, back to front), how many sheets can be open, and the post-processing defaults (profile, layer, warm-up profile); no enum mirrors the layers. Read through `ScreenSheetSettings.Current`: in the Editor the asset registered as the config object `ToriStudio.ScreenSheets.Settings` (`EditorBuildSettings`, saved in `ProjectSettings/`), in a build the one loaded from Preloaded Assets (its `OnEnable` sets it), so neither its folder nor `Resources` matters. Edited only on the settings page; its own Inspector just links there |
| `ScreenSheetPostProcessService.cs` | applies post-processing to the one Volume: the post-processing sheet's override or the common default, the warm-up profile, or off; also gives a sheet's last post-processed layer number (`UntilLayerOf`: its override, or the common default). The manager hands it the Volume and the settings |
| `ScreenSheetRendererFeature.cs` | draws the plan, with the layer values already in its steps (it reads nothing but the facade's `Plan`) (on `Runtime/Assets/Renderer/UniversalRenderer.asset`, which only `ScreenSheetCamera.prefab` selects; every other camera, the Scene view included, uses the pipeline's default renderer `UniversalRenderer_Editor.asset`, which has no features and draws every layer). Every draw step gets a depth-stencil of its own, cleared each frame and sized like the colour, because uGUI's `Mask` clips with the stencil and silently stops clipping without one (`RectMask2D` does not need it); the camera's depth is not used, since after post-processing its size can differ from the colour's |
| `SheetLayout.cs`, `SortingLayerNameHelper.cs`, `SortingLayerTable.cs` | everything about the sorting layers themselves: `SheetLayout` (pure: positions from the layer count and sheet count), `SortingLayerNameHelper` (names, pure), `SortingLayerTable` (looks the names up in Unity's list: template ↔ runtime ids, and the values of the runtime layers to draw with (`RuntimeValues`, one per position, empty when layers are missing). An instance the facade builds once in `Initialize` and hands to the registry, the state list, the planning and warm-up services (for the plan) and the sheets (through `ScreenSheetFacade.Instance`); changing the layers or the settings during Play takes effect next Play. The Editor and the tests read `ScreenSheetSettings.Current` directly. Static until 2026-11-29) |
| `Editor/ScreenSheetEditor.cs`, `Editor/ScreenSheetSettingsEditor.cs` | the sheet's Inspector; the settings asset's Inspector (a link to the page) |
| `Editor/ScreenSheetSettingsProvider.cs` | **Project Settings > Screen Sheet** (below); `Tools > ScreenSheet > Settings` opens it (`ScreenSheetSortingLayerMenu.cs`) |
| `Editor/ScreenSheetSettingsStore.cs` | which settings asset is used (the config object and Preloaded Assets), creating the default one, and writing the layers and sheet count |
| `Editor/ScreenSheetSortingLayerPlanner.cs`, `ScreenSheetSortingLayerSync.cs`, `ScreenSheetSortingLayerAutoSync.cs` | keeping Tags and Layers as the settings say: the order and ids, pure (`ScreenSheetSortingLayerPlannerTests`); reading and writing `TagManager.asset`; when it runs |
| `SortingLayerIdAttribute.cs`, `Editor/SortingLayerIdDrawer.cs` | an `int` field shown as a sorting-layer dropdown (the settings' layers and a sheet's post-processing layer) |

## Sorting layers

**The draw order is the Tags and Layers definition order**, the same order `GraphicRaycaster` uses to decide which click wins. Code does not hold an expected list. The plan thinks in positions (`SheetLayout`: `sheet index × layer count + layer`), and `SortingLayerTable` turns the two ends of each range into layer values by name when the plan is built, so the runtime layers need not be contiguous: whatever is defined between them is drawn in its defined place. The rules the drawing relies on, checked by `ScreenSheetSetupTests`:

- the templates are below the first runtime layer (so they are never drawn);
- the runtime layers go up in index order, and within an index in the settings' list order;

**Every sorting layer belongs to the settings** (since 2026-12-06). Tags and Layers holds exactly `Default`, then the templates in the settings' order, then the runtime layers (`Runtime_<layer name>_<index>`) in index / template order, and nothing else. A layer the settings do not own could never be drawn correctly: the feature draws everything, so one outside the runtime range is not drawn at all, and one between runtime layers is drawn as part of whichever sheet's range contains it.

- **Project Settings > Screen Sheet** is the only place to change them: the templates are edited there (name, order, add, remove; confirmed with Apply, and removing asks first, since assets on that layer lose it), the sheet count applies as soon as it is entered, and the post-processing defaults are edited in place. It also shows whether Tags and Layers matches.
- **The settings win.** `ScreenSheetSortingLayerAutoSync` puts Tags and Layers back as the settings say when scripts load, when the settings asset is saved or imported, and when Tags and Layers changes (there is no event for that, so the Editor update compares the layer list once a second): missing layers are created, others are deleted, the order is fixed, and a console message lists what changed. Deleting runtime layers is safe, since only code assigns them.
- **Ids are kept.** Assets refer to a sorting layer by id, so a template keeps its id (stored in the settings with its name); renaming one renames the layer and its runtime layers in place, so assets stay connected, and a template deleted in Tags and Layers is recreated with the same id. Runtime layers keep theirs too.
- **On a fresh project** (the package just added), the first load creates `Assets/Settings/ScreenSheetSettings.asset` with the default templates `Back` / `BackEffect` / `Front` / `FrontEffect` (taking over layers of those names if they exist) and 15 sheets, registers it and creates the layers. A project that already has a settings asset (registered in `ProjectSettings/`) is left as it is.
- Before 2026-12-06 templates were made by hand, only missing runtime layers were created (by a menu, then automatically), and other layers were left alone.

- **Assets use template layers only** (no runtime layer, no unknown id: tested).
- The background city sprites (MapScene, BattleScene) were on `Default`, under `UI_Back`; they are now on `Back` with their order lowered by 1000, so they stay under `BackCanvas`.

## Sheets

| Kind | Where | Covers | Activated | Removed |
| --- | --- | --- | --- | --- |
| scene | a root object named `ScreenSheet`, with `BackCanvas` / `Canvas` / `PopupCanvas` as its children (`EventSystem` and the scene's scope, which draw nothing, stay outside); the scope holds it in `SceneLifetimeScopeBase._screenSheet` (tested) | its subtree | the scene's entry (`SceneEntryBase.EnterAsync`, awaited by the scope's `SceneEnterSequence`) | its own `OnDestroy` |
| window | the prefab root (with the nested Canvas, Override Sorting on, and `GraphicRaycaster`) | its own subtree | `WindowTransition.PlayOpen` | `WindowTransition.OnDisable` (end of the close animation, hide, unload) |
| system | the root of a `GameBoot` part's prefab (`Prefabs/Boot/`), listed bottom to top in `ScreenSheetFacade._systemSheets` (set on the camera inside `GameBoot.prefab`): close burst < tutorial < toast < transition (tested) | its own subtree | `ScreenSheetFacade.Initialize` (`ActivateAsSystem`), before the parts are initialized | never (they live for the whole game) |

- The walk **stops at a nested sheet**, so the scene does not rewrite the windows under its `PopupCanvas`, and the market does not rewrite its chip-install window.
- **Scenes and windows are the same shape**: a sheet is its own subtree, and anything under it (including things instantiated later, through `ScreenSheetBinder`) finds it by walking up its parents. Until 2026-11-28 the scene's sheet covered every root of the scene and was looked up by scene through a table in the registry; nesting the roots under it removed that table and the scene / window special case, and the scene's composition root (now its scope) holds the sheet directly.
- **Dependencies run one way**: window (`WindowTransition`) → sheet → registry (through `IScreenSheetEntry`). The sheet registers and unregisters itself and rewrites its own layers when the registry tells it a new index; the registry never names `ScreenSheet`. (On 2026-11-28 this replaced a version where the sheet and the registry called into each other.)
- **Opening again moves a sheet to the top** (the shared confirm dialog). A sheet that leaves closes the gap; the ones above get a lower index and are rewritten (`Reapply`).
- **System sheets stay on top.** A scene or window is pushed right under them, so the indices are shared and shift as windows open and close (the system sheets are only rewritten; their order never changes). Their options are all off (tested): a system sheet with `blockBehindInput` on would block every sheet below it, and `blurBehind` / `postProcess` / `skipBehind` would act on the whole screen. Until 2026-12-06 they were not sheets: they drew on `System_*` sorting layers above the runtime layers, with a separate `SortingLayerRangeRendererFeature`, and the facade only bound their canvases (`_systemCanvases`). Making them sheets lets their prefabs use the template layers like everything else.
- **Leaving rewrites back to the templates** at once (`OnIndexChanged(-1)`), so a window opened without being activated is not drawn (instead of showing up on a stale layer). Nothing keeps a left sheet's layers: what has to outlive a window (its close burst) is a system sheet instead (`WindowDissolveBurst`). (Until 2026-11-29 `ScreenSheet.Deactivate(keepLayersUntil)` let a sheet linger on its old layer until a `UniTask` ended, for each window's own burst.)
- **More sheets than the settings allow (15, the four system sheets included)**: the extra ones keep their template layers, which are never drawn, and an error is logged once. Since the system sheets are on top, they are the first to go, so the limit is set with room to spare (raised from 11 on 2026-12-06).
- Settings (Inspector, `ScreenSheetOptions`; an abstract base class was rejected on 2026-11-29: it would only move the properties, and tie the registry to a MonoBehaviour): `skipBehind` (off), `blurBehind` (off; every window has it on), `blockBehindInput` (on), `postProcess` (off; when on, two overrides of `ScreenSheetFacade`'s defaults appear, each a check box that shows its value: `postProcessUntilLayer` — a sorting layer picked from the settings' layers, anything else meaning "the whole sheet" (tested) — and `volumeProfile`). The defaults are the common settings' `ScreenSheetSettings._defaultPostProcessUntilLayer` (`BackEffect`) and `_defaultVolumeProfile` (`CyberVolumeProfile`), tested to be set. Every scene: post-processing on, no overrides. (Until 2026-11-29 every scene set the layer and profile itself.)

## Rewriting

- **The sheet collects its targets each time it opens** (`Activate`) and keeps them; renumbering and the return to the templates while it is registered rewrite that held list (destroyed entries are skipped). Things instantiated under it later are added by `ScreenSheetBinder` (`ScreenSheet.ApplyTo`); a Canvas or Renderer created in code without a binder would be missed until the sheet opens again, which is why prefabs with either need a binder (tested). Re-collecting on every rewrite would be safer still, but rewrites are rare and the held list was chosen (2026-11-28).

- Each template layer becomes the runtime layer of the index; a runtime layer is re-derived from its template, so rewriting twice gives the same result. `Default` is untouched.
- **Every Canvas is rewritten**, including nested ones with Override Sorting off: `StatusEffectView`'s tooltip turns it on only when it opens.
- **Root canvases are bound to the camera** (`ScreenSpaceCamera`) before their layer is set: a canvas with no camera is treated as Overlay and silently ignores `sortingLayerID`. Scenes keep the camera field empty.
- Prefabs instantiated under a sheet after it opened need a `ScreenSheetBinder` on their root (`StatusEffectView`, `UnitView`); `ScreenSheetSetupTests` fails for a prefab with a Canvas or Renderer that has neither a sheet nor a binder above it. Code that sets a sorting layer at run time should set a template and call `ScreenSheet.ApplyTo`.

## Input

No `GraphicRaycaster` is touched. The EventSystem collects every raycaster's hits and, for raycasters on the same camera, orders them by the hit's sorting layer value (the definition order; `EventSystem.RaycastComparer`), sending input to the first. `ScreenSheetInputBlocker`, one extra raycaster on the camera object, adds a full-screen hit while a sheet with `blockBehindInput` is open: on that sheet's first runtime layer, order `int.MinValue` (`ScreenSheetRegistry.InputFloorLayer`, the top-most such sheet; 0 when none, or when it is the bottom sheet). That sheet and everything above it (later sheets, the system sheets such as the tutorial) sort above the lid and work as before; every sheet below sorts under it, so its clicks and hovers land on the lid, which does nothing. Raycasters created later are covered automatically.

This leans on uGUI's ordering rule, so `ScreenSheetInputBlockerPlayModeTests` runs real `EventSystem.RaycastAll` calls through it. Until 2026-11-28 each sheet disabled the raycasters of the sheets below and remembered which ones to re-enable.

## The frame

`ScreenSheetPlanningService` plans the frame in `RenderPipelineManager.beginContextRendering` (before the camera's Volume update, so the profile applies the same frame):

0. **Range.** From the start up to the top-most open sheet.
1. **Start.** The top-most sheet with `skipBehind`; nothing below it is drawn.
2. **Post-processing.** The top-most sheet at or above the start with `postProcess`; its profile (its override, or the facade's default) goes on the Volume (disabled when there is none). Everything up to its `postProcessUntilLayer` layer (likewise) is drawn **before** post-processing (`BeforeRenderingPostProcessing`), the rest **after** (`AfterRenderingPostProcessing`; URP then renders post-processing into an intermediate texture).
3. **Blur.** The top-most sheet at or above the start with `blurBehind`; it blurs everything drawn so far right before that sheet's `Back`. If that sheet is at or below the post-processing sheet, the blur is before post-processing; above it, after.
4. The system sheets need nothing of their own: they are the top-most sheets with every option off, so they fall after the post-processing boundary and above any blur.

The camera's post-processing is **always on**: switching it would change the HDR / anti-aliasing path and shift the look. Not using a profile costs one fullscreen pass.

### No fade

The blur is on, at full strength, for as long as the plan says (a sheet with `blurBehind` is open: from the start of a window's opening to the end of its closing), and off otherwise. A window opening over another blurs the one behind at once, and closing it brings that one back sharp at once. Only the window's dim (its scrim) fades. Until 2026-12-06 `PopupBlurController` (a static strength, pushed and popped by `WindowTransition`) faded the blur in with the first window and out with the last, and the shader mixed by that strength; it was removed at the user's request once the sheets decided the blur on their own (the per-window region fade went on 2026-11-28).

## Warm-up

The first frame after start-up renders into a small off-screen texture with the warm-up profile (`ScreenSheetSettings._warmupProfile`, `CyberVolumeProfile`) and one blur, so the post-processing and blur shaders are loaded before anything is shown (Android and WebGL compile variants on first use). `ScreenSheetSetupTests` fails if a sheet's profile uses an effect the warm-up profile does not.

## Editor notes

- In Edit mode there is no camera (it is created on Play), so the Game view does not show the scene as it will be drawn. Check layout in the Scene view and the look in Play mode.
- The Scene view (and any camera without the `ScreenSheetFacade`) draws every layer in one pass, so it still shows everything.
