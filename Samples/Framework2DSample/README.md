# Framework2D Sample

[Memory Rogue](../../README.md) から切り出したパッケージだけで動く、最小のプロジェクトです。
5 秒間にボタンを何回押せるかを数えるだけのゲームですが、起動・画面の行き来・ウインドウ・効果音・保存がひととおり入っています。

![遊ぶ画面と結果のウインドウ](Docs/screens.png)

- 新しい 2D ゲームを始めるときの**ひな形**
- 土台のパッケージが、元のゲームに頼らず使えることの**確認**

## 動かし方

1. Unity 6000.3.24f1 で `Samples/Framework2DSample` を開く
2. 再生する（どのシーンを開いていても、土台のパッケージが持つ `BootScene` から始まる）

パッケージは写しを持たず、`Packages/manifest.json` からリポジトリの `Packages/` を相対パス（`file:`）で参照しています。
このフォルダだけを別の場所へ写すときは、その行を Git の URL などに書き換えてください。

## 全体の流れ

```mermaid
flowchart LR
    Boot["BootScene（パッケージ）<br/>AppBoot.prefab<br/>AppLifetimeScope<br/>AppBootEntryPoint"]
    Title["Title.unity<br/>TitleLifetimeScope<br/>TitleEntry"]
    Play["Play.unity<br/>PlayLifetimeScope<br/>PlayEntry"]
    Result["ResultWindow.prefab"]
    Boot -- "TitleSceneData" --> Title
    Title -- "PlaySceneData（1回の秒数）" --> Play
    Play -- "ResultShowData（点、新記録か）" --> Result
    Result -- "TitleSceneData（その回の点）" --> Title
```

- **起動**のシーンと順番は土台が持っていて、アプリは `AppBoot.prefab` を用意し、間を埋めるだけです。出すプレハブは `Assets/Settings/BootSettings.asset` にあります（候補が 1 つなら自動で選ばれます）。
- **シーン**へは、必ずデータを持って入ります。行き先はデータの型が知っているので、`LoadScene(new PlaySceneData(5f))` と書くだけです。
- **シーンの準備**（ウインドウの生成も含む）が終わるまで、遷移の覆いは外れません。
- **ウインドウ**はシーンに置かず、データから生成します。どのシーンから使われているかは知りません。

## 読む順番

| 順 | ファイル（`Assets/Scripts/`） | 分かること |
| --- | --- | --- |
| 1 | `Boot/AppLifetimeScope.cs`、`Boot/AppBootEntryPoint.cs` | アプリが起動で書くこと |
| 2 | `Scenes/Title/` | 画面 1 つの最小の形 |
| 3 | `Scenes/Play/` | ルール（`TapRoundModel`）と表示の分け方、ウインドウの使い方 |
| 4 | `Window/Result/` | ウインドウ 1 つの形 |
| 5 | `Common/BestScoreRepository.cs` | 保存の足し方 |

## 画面を足すには

1. `XxxSceneData`（`SceneTransitionData` を継ぐ）を作り、行き先のシーン名と、渡したいものを持たせる
2. `XxxViewHolder`、`XxxPresenter`、`XxxEntry`、`XxxLifetimeScope` を `Scenes/Title/` にならって作る
3. シーンに 2 つ置く
   - `ScreenSheet` を付けたオブジェクト。描くものはすべてこの子に置く
   - `XxxLifetimeScope` を付けたオブジェクト。Inspector で上のシートと View を割り当てる
4. シーンを Build Settings に加え、`_navigator.LoadScene(new XxxSceneData())` で行く

カメラ、EventSystem、AudioListener は `AppBoot.prefab` に 1 つずつあるので、シーンには置きません。

## 使っているパッケージ

| パッケージ | 役割 |
| --- | --- |
| `framework2d.vcontainer` | 土台。起動の順番、シーンのスコープ、View と Presenter の基底 |
| `scenetransitions` | 覆いをかけたシーンの切り替え |
| `windowhosting` | ウインドウの生成と破棄 |
| `screensheets` | 重なりの順番、後ろのぼかし、後ろの入力止め |
| `soundplayback` | 効果音と BGM |
| `localdata`、`savefiles` | 保存（土台には含まれず、要るゲームだけが足す） |

ほかに VContainer、UniTask、Unity の URP・uGUI・Input System を使います。
Localization は土台が参照しているため一緒に入りますが、使わないなら設定は要りません。

素材はすべてこのプロジェクト用に作ったものです（図形と、コードで合成したクリック音）。文字は Unity の組み込みフォントなので、表示は英語にしています。
