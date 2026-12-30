# 🏛️ 設計資料

このプロジェクトのコード設計の要点。AI への指示を兼ねた細かい決まりは [CLAUDE.md](../CLAUDE.md)（英語）にある。

## 🗺️ シーン構成

```
BootScene ──▶ TitleScene ──▶ MapScene ⇄ BattleScene
                                │
                                └──▶ EndingScene ──▶ ResultScene ──▶ TitleScene
```

| シーン | 役割 |
| --- | --- |
| 🚀 Boot | 起動だけ。常駐する部品を用意して、最初の画面へ進む |
| 🏠 Title | モード選択（ストーリー / チャレンジ / コレクション / オプション） |
| 🧭 Map | ステージ進行。デッキ編集・マーケット・強化はこの上のウインドウ |
| ⚔️ Battle | ターン制カードバトル。単体で再生しても動く |
| 🎬 Ending / 🏆 Result | クリア演出とスコア・ランク |

## 🧱 レイヤー（MVP + UseCase）

```mermaid
flowchart LR
    View -- 入力 --> Presenter
    Presenter -- 表示 --> View
    Presenter -- 手順のある操作 --> UseCase
    UseCase --> Model
    Presenter -- 1つの Model で済む操作 --> Model
    Model -- 変化の通知（R3） --> Presenter
```

View の入力は、必ず Presenter が受ける。UseCase を挟むのは、複数の Model にまたがる操作や、保存・シーン遷移を伴う操作だけ。1 つの Model で済む操作（マーケットの個数の増減など）は、Presenter が Model を直接呼ぶ。

- 📦 **Model** — 状態を持ち、R3 で公開する（値は `ReadOnlyReactiveProperty`、出来事は `Observable`）。**Unity の API を呼ばない**。
- ⚙️ **UseCase** — 複数の Model や保存・遷移にまたがる手順。
- 🔌 **Presenter** — Model の変化を View に流し、View の入力を UseCase か Model に渡す。すべて `PresenterBase` を継承し、
  コンストラクタは保持のみ → `Initialize()` で購読 → `Dispose()` で解除。言語切替は `OnLocaleChanged()`。
- 🖼️ **View** — `MonoBehaviour`。表示と、入力を R3 の `Observable` で知らせるだけ。ルールは持たない。
- 🧩 **ViewHolder** — シーンの View 参照を束ねる純クラス。スコープのフィールドとして Inspector で紐付ける。
- 🏗️ **Scope / Entry** — シーンのコンポジションルート。VContainer のスコープ（`SceneLifetimeScope<TData, TEntry, TViewHolder>`）は登録だけを行い、Entry（`SceneEntryBase`）が始める順番を持つ。破棄はコンテナが作った逆順で行う。

## 📁 フォルダ

```
Assets/Scripts/
├── Scenes/<Scene>/       画面ごとの状態・流れ・表示
├── Window/<Name>/        ウインドウ 1 つにつき 1 フォルダ
├── Boot/                 起動。常駐する部品とサービスをまとめて用意する
├── PackageImpl/<Name>/   下のパッケージに渡す、このゲームの分（シーン名、遷移データ、保存する形 …）
├── Features/<Name>/      ゲームそのもの（Battle / Run / Cards / CardPacks / Statuses / Units / Palette）
├── Foundation/<Name>/    ゲームのルールを知らない土台（ローカライズ・マスターデータ・音の ID・演出の部品など）
├── Editor/               エディタ拡張（データ編集、シミュレータ）
└── Tests/                EditMode / PlayMode

Packages/com.toristudio.*/    ゲームを知らない仕組み（埋め込みパッケージ）
Samples/Framework2DSample/    パッケージだけで動く最小のプロジェクト
```

- 🎲 **ゲームのルールは `Features/`** に置く。使う画面が 1 つだけでも、値段・上限・勝敗などの決まりはここにある。
- 🖥️ 画面の状態と流れ（選択中のタブ、保存、シーン遷移など）は `Scenes/` と `Window/` に置く。

### 依存の向き

**上の層は、下の層をどれでも使える。下の層は、上の層を使えない。**

| 層（上から順） | 役割 |
| --- | --- |
| `Scenes` / `Window` と、`Boot` | 画面と、起動。この 2 つは互いに使わない |
| `PackageImpl` | セーブ・遷移データなど、ルールとパッケージをつなぐ |
| `Features` | ゲームのルール |
| `Foundation` | ゲームのルールを知らない土台 |

- 🎲 `Features`（ルール）は、どう保存されるかも、どの画面で使われるかも知らない。
- 💾 セーブは、ルールの状態（`RunState`、`ClearRecords`）と保存する形（`RunSaveData`、`ClearSaveData`）を、`PackageImpl` の Mapper が変換する。
- 🚀 `Boot` は全部をまとめて用意する役なので、下の層をどれも使う。反対に、`Boot` を使う層は無い。
- 🙈 シーンは、`PackageImpl/WindowHosting/` の InitData とハンドラ越しにウインドウを使うので、中の型を知らずに済む（例外は戦闘中のログ表示 `BattleLogFeedView` で、ログウインドウの行の View を使い回す）。ウインドウからシーンは参照しない。

次の参照は禁止で、`SceneDependencyTests` が検出する。

- シーン → 別のシーン
- ウインドウ → シーン、別のウインドウ
- `Boot` / `PackageImpl` / `Features` / `Foundation` → シーン、ウインドウ
- `Foundation` → `Features`、`PackageImpl`、`Boot`
- `Features` → `PackageImpl`、`Boot`
- `PackageImpl`、シーン、ウインドウ → `Boot`
- `Features` のルールとデータ → View、Presenter
- シーンの中のモジュール → 別のモジュール（次の節）

パッケージは別のアセンブリなので、ゲームの型を使うとコンパイルが通らない。

## 🧩 シーンの中のモジュール

クラスの多い BattleScene と MapScene は、機能ごとのモジュールに分ける。

| シーン | モジュール |
| --- | --- |
| ⚔️ Battle | `Piles`（手札・実行リスト・山札）/ `Units` / `Monitor`（詳細とログ）/ `Match`（決着と退出）/ `Windows` |
| 🧭 Map | `RunRule`（進行と保存）/ `Route`（道のり）/ `Windows` / `Tutorial` |

- 🚪 モジュールの入口は `〜Facade` 1 つ。中の型を外から使うと、テストが失敗する。
- 🔗 モジュール同士は直接参照しない。つなぐのは、すべてのモジュールを知ってよい `Scope/` だけ。
- 📥 Facade が受け取るのは、自分に必要なもの（Context）と、他のモジュールとのやり取り（Connections）の 2 つ。

## ⚔️ バトルの進み方

ルールと、画面の都合（待ち時間・表示の順番）を分けている。

| 担当 | 役割 |
| --- | --- |
| `Features/Battle/BattleProgress` | ターンの中で何がどの順に起きるか、いつ決着するか。待たない。画面を知らない |
| `Scenes/BattleScene/Scope/BattleFlow` | 上を、目で追える速さで進める。待ち時間と、表示する順番を持つ |
| `Scenes/BattleScene/Scope/BattleTargetingFlow` | 選んだコマンドを誰に向けるか |

ルールだけで戦闘が最後まで動くので、エディタの**バトルシミュレータ**とストーリーシミュレータは、ゲームと同じルールで何百戦も回して勝率を比べられる。乱数は外から渡すため、同じ条件とシードなら同じ戦闘になる。

## 📦 パッケージ

| パッケージ | 役割 |
| --- | --- |
| `framework2d.vcontainer` | 起動の順番、シーンのスコープと Entry、Presenter とコンポーネントの基底、起動のシーン |
| `scenetransitions` | シーンの読み込みと、切り替え中の覆い |
| `screensheets` | 描画順、ブラー、ポストプロセス、背面の入力の遮断 |
| `windowhosting` | ウインドウの生成と破棄 |
| `soundplayback` | 効果音と BGM の再生 |
| `localdata` / `savefiles` | 保存データの出し入れ / 暗号化したファイルの読み書き |
| `tutorials` | チュートリアルの進行 |
| `debugmenu` | デバッグパネル（リリースビルドには入らない） |

- `framework2d.vcontainer` が依存するのは、画面に必要な 4 つ（`scenetransitions` / `screensheets` / `windowhosting` / `soundplayback`）だけ。残りは必要なプロジェクトが足す。
- 使い方は [Framework2D Sample](../Samples/Framework2DSample/README.md) が最小の例になっている。

## 🚀 起動

フレームワークの `BootScene` から始まり、設定（`BootSettings`）で指した `GameBoot.prefab` が出る。その根の `GameLifetimeScope` が全シーン共通の依存を登録する。

```
マスターデータ ─▶ セーブデータ ─▶ 常駐する部品 ─▶ 音・言語の読み込み ─▶ 最初の画面へ遷移
```

順番はフレームワークの `AppBootEntryPointBase` が持ち、ゲームは `GameBootEntryPoint` でその中身を埋める。シーンも同じで、始まる手順はフレームワークが、登録は各シーンの `〜LifetimeScope` が、中身の順番は `〜SceneEntry` が持つ。

## 🔀 シーン遷移

- `ISceneNavigator.LoadScene(data)`（`SceneTransitionFacade.LoadScene` の包み）だけを使う（`SceneManager` を直接呼ばない）。
- 遷移データ（`SceneTransitionData`）が**行き先を自分で持つ**。1 型 = 1 行き先。型は `PackageImpl/SceneTransition/TransitionData/` に置き、どのシーンにも属さない。
- 受け取り側はシーンのスコープ。`LifetimeScopeSceneEnterHook` が遷移データを VContainer に積み、スコープが `TData` として登録するので、Entry や UseCase はコンストラクタで受け取る（単体再生時はシーンごとの StandaloneData アセットから作った仮データ）。
- 戻り値は「どう包んで返すか」を呼び出し側が関数で渡す（`CreateReturnData`）。呼ばれた側は戻り先を知らない。
- 🧊 シーンをまたぐ ScriptableObject は **ID で渡し**、`MasterDataManager` で引き直す(一覧は常駐する `GameBoot.prefab` が持つので、アンロードされない)。
- 💾 シーンをまたいで残る状態は、`LocalDataFacade`（`Packages/com.toristudio.localdata/`）に登録したリポジトリ（このゲームの分は `PackageImpl/LocalData/`）に置く。起動時にすべて読み込む。
- ✨ 切り替え中は `GlitchSceneTransitionEffect` のグリッチが画面を覆い、フリーズを見せない。

## 🪟 ウインドウ

ウインドウはシーンに配置せず、**生成する**。

```
InitData ──▶ WindowHostingFacade.Create ──▶ Handler.Show(showData)
                │
                └─ WindowCatalog から prefab を引き、PopupCanvas に生成
```

- 📝 **InitData** — 動くのに必要な全部（値を読む `Func`、結果を返す `Action`、変化の通知、確認ダイアログのハンドラ）。**Model は渡さない**ので、ウインドウがシーンの状態を勝手に変えられない。
- 📬 **ShowData** — 開くたびに渡すもの。型で縛られ、間違えるとコンパイルエラー。
- 🎛️ **Handler** — `Show` / `Hide` / `Dispose`。シーンのウインドウの Service が `CreateWindows()` でまとめて作る。
- ✅ 確認ダイアログは 1 つを共有し、答えは `ConfirmShowData` のコールバックで返る。
- 📋 ボタンが並ぶだけのウインドウは `MenuWindowInitData` で作る（新しい View 不要）。
- 🌫️ 開閉アニメとブラーは `WindowTransition` に統一。最前面のウインドウだけがくっきり見える。

## 💡 設計の約束ごと

- 🔁 **相互参照は作らない**。片方に知らせの口（Model と View は R3 の `Observable`、一度つなぐだけの所は `event` / `Action` / `Func`）を持たせ、両方を知るのはコンポジションルート（スコープと Entry）だけ。
- 📣 デリゲートは `.Invoke(...)` で呼ぶ。
- 🧮 数値と仕様はアセットに。キャンペーンの調整値は `RunBalance.asset` に集約。
- 🌐 表示テキストはすべてローカライズテーブル経由。キーはデータの ID そのもの。
- 🔤 UI は `CommonText` / `CommonButton` を使う（生の TMP / Button は禁止、テストで検出）。
- ✂️ 1 クラス 1 責務。200 行を超えたら分割を検討（行数だけで分割はしない）。
- 💬 コメントは「何を」ではなく「なぜ」を書く。

## 🧪 テスト

`Assets/Scripts/Tests/` の NUnit テスト（`com.unity.test-framework`）と、各パッケージの中のテスト。Model / UseCase は EditMode、Play モードが必要なものだけ PlayMode。
エディタを開いたまま実行するには：

```powershell
unity command test run --mode all --async-tests true --filter "ToriStudio" --filter-type assembly --wait
```

ゲームの分だけなら `--filter "ToriStudio.MemoryRogue.Tests"` にする。

ロジックのほかに、設計の約束もテストで見張る：依存の向き（`SceneDependencyTests`）、資料に書いた名前が実在すること（`DocReferenceTests`）、翻訳とフォントの抜け、カタログへの登録漏れ、Inspector の参照切れなど。

## 🎨 アセット

- キャラクター・コマンド・UI のアート（`Assets/Art/`）は Python で生成した**オリジナルのプレースホルダー**。生成スクリプトは git に入れていない。
- BGM・効果音・マップとバトルの背景は Asset Store の素材（`Assets/@Temp/`、git には入れない）。
- 第三者素材とライセンスは [CLAUDE.md](../CLAUDE.md) の「Art, fonts and copyright」を参照。
