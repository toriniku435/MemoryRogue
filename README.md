# Memory Rogue

**コマンドを組んで、ネットワークの深層へ。**
サイバー × ポップ × ピクセルの世界で遊ぶ、デッキ構築ローグライク。

▶️ **[ブラウザで遊ぶ](https://toriniku435.github.io/MemoryRogue/)**（PC 推奨）

🎬 **[プレイ動画を見る](https://www.youtube.com/watch?v=1BVqHs7HvQA)**（YouTube）

## <a id="ai"></a>🤖 AI の利用

このゲームは、AI コーディングツールの Claude Code を使って開発しています。

- **AI に任せていること** — 実装、テストと資料の作成、設計案の比較、依存や不要なコードの洗い出し
- **自分で行っていること** — ゲームの仕様と遊び心地、設計の方針と採用・不採用の判断、クラスの役割と依存の向きを中心にしたコードレビュー、動作の確認
- **決まりの伝え方** — 設計とコードの決まりは会話の中で伝え、AI が [CLAUDE.md](CLAUDE.md) に書き留めて、次の作業でも守るようにしています
- **崩れを防ぐ仕組み** — 依存の向きや翻訳の抜けなど、人の目では見落としやすい決まりは自動テストで確かめています

動くプロトタイプを先に作り、いまは設計を見直しているところです。全体の構造 → モジュール → 個々のクラスと、見る範囲を少しずつ狭めながら、自分の目で確かめて整えています。

## 🌟 アピールポイント

画面まわりの土台づくりと、作る人が使いやすい道具づくりに力を入れています。

| ページ | 概要 |
| --- | --- |
| 🏛️ [プロジェクト設計](https://github.com/toriniku435/MemoryRogue/wiki/Project-Design) | ルールと画面を分け、分け方の約束をテストで見張る |
| 🖼️ [ScreenSheet](https://github.com/toriniku435/MemoryRogue/wiki/Screen-Sheet) | 拡張しやすい描画順の仕組み。カメラ 1 つで画面を重ね、その間にぼかしなどの処理を挟める |
| 📦 [パッケージとフレームワーク](https://github.com/toriniku435/MemoryRogue/wiki/Packages-and-Framework) | 次の 2D ゲームでも使える土台を、ゲームから切り離す |
| 🗂️ [ゲームデータ編集ツール](https://github.com/toriniku435/MemoryRogue/wiki/Game-Data-Tool) | 散らばったゲームデータを、1 つの画面で見渡して直せる |

## 🎮 どんなゲーム？

![タイトル](docs/images/title.png)

![バトル](docs/images/battle.gif)

| マップ | コマンドビルド |
| --- | --- |
| ![マップ](docs/images/map.png) | ![コマンドビルド](docs/images/deck.png) |

あなたはネットワークに潜るハッカー。
戦いに使うのはカードではなく **コマンド**。デッキを「プログラム」として組み上げ、ウイルスやトロイの木馬といった敵を倒しながら、階層を一つずつ奥へ進みます。

- 🧩 **デッキ構築** — 攻撃・防御・ウイルス・自己強化など 40 種以上のコマンドから、自分だけのデッキを組む
- 🗺️ **ローグライク** — 勝てば報酬で強くなり、負けても「バックアップブースト」で立て直せる
- 👀 **先読みバトル** — 敵の次の行動が見えるので、それに合わせて一手を考える
- 🏆 **スコアとランク** — クリア時の結果で E〜SSS のランクがつく

## 🕹️ 遊び方

### バトル

1. ターンの初めに、デッキから **バッファ**（手札）にコマンドが読み込まれる
2. コマンドをクリックすると、**コマンドメモリー**（最大 3 つ）に書き込まれる
   - コマンドは **メモリー残量** を消費する
   - 敵が複数いるときは、敵をクリックして優先ターゲットを選べる
3. **実行** を押すと、メモリーのコマンドが順に実行され、敵のターンへ
4. 敵の HP をすべて 0 にすれば勝利 🎉

> 💡 敵の HP バーの下に「次の行動」が表示されている。ブロックで受けるか、先に倒し切るか。

### マップ

- 🔌 **接続開始** — 次の階層のバトルへ
- 🛠️ **コマンドビルド** — デッキの編集（最大 10 デッキを保存）
- 🛒 **マーケット** — トークンでチップ（コマンドのパック）や単品のコマンドを買う
- ⬆️ **ユニット強化** — HP とメモリー上限を上げる
- 🔍 **敵詳細** — 次の階層の敵の能力とコマンドを確認する

初めての方は、ストーリー開始時のチュートリアルがおすすめです。

## 🎲 モード

| モード | 内容 |
| --- | --- |
| 📖 ストーリー | エピソードごとに全 10 階層。最深部にはボスが待つ |
| ⚔️ チャレンジ | ノーマル（30 階層）/ ハード（60）/ マスター（100）/ エンドレス。敵はランダムで、10 階層ごとに強くなる。負けたら終わり |
| 📚 コレクション | 手に入れたコマンドと、戦った敵の図鑑 |

## 🚧 これから

遊びの流れは最初から最後まで通っていますが、中身はまだ作りかけです。

- **中身の量産** — ストーリー・コマンド・敵・ステージを増やす。いまの敵はボスを含めて 5 種類で、エピソード 2・3 は 1 と同じステージを仮に置いている
- **バランス調整** — コマンドや敵の強さ、報酬の量を詰める
- **デザインの置きかえ** — AI が作った仮のキャラクター・コマンド・UI の絵を、正式なものに差し替える

## 🖱️ 操作

| 操作 | マウス | タッチ |
| --- | --- | --- |
| コマンドを使う | クリック | 2 回タップ |
| 詳細を見る | カーソルを合わせる | 1 回タップ |
| 選択をやめる | 何もない場所をクリック | 何もない場所をタップ |

## 🛠️ 技術

- **Unity 6**（6000.3）/ C# / uGUI
- **URP** — Renderer Feature と Render Graph で、画面の重なり・ぼかし・ポストプロセスの範囲を制御（[ScreenSheet](https://github.com/toriniku435/MemoryRogue/wiki/Screen-Sheet)）
- **VContainer / R3 / UniTask** — 依存の受け渡し、変化の通知、非同期処理（[VContainer と R3 を選んだ理由](https://github.com/toriniku435/MemoryRogue/wiki/Project-Design)）
- 対応：Windows・Android・WebGL
- 日本語 / English 対応（Unity Localization）
- キャラクター・コマンド・UI のピクセルアートは、AI が Python のコードで描いた仮のもの
- BGM・効果音・背景は Unity Asset Store の素材（下記クレジット）

コードの設計（MVP、シーン遷移、ウインドウの仕組みなど）は 👉 **[設計資料](docs/architecture.md)** にまとめています。

起動・シーン遷移・ウインドウ・保存などの仕組みはパッケージに切り出してあり、それだけで動く最小のプロジェクトが 👉 **[Framework2D Sample](Samples/Framework2DSample/README.md)** です。

## 🎵 クレジット

次の Unity Asset Store の素材を使用しています（Standard Unity Asset Store EULA）。
ライセンスの都合上、**このリポジトリには含まれていません**。`Assets/@Temp/` にインポートして使います（`.gitignore` で除外）。
インポートしなくてもプロジェクトは開けますが、音が鳴らず、マップとバトルの背景が出ません。

| 素材 | 制作 | 用途 |
| --- | --- | --- |
| [Cute Pop Electro Pack Vol.1](https://assetstore.unity.com/packages/audio/music/pop/cute-pop-electro-pack-vol-1-254913) | Rabbbbbbbbbbie | BGM |
| [The Complete UI Sound Effects Library](https://assetstore.unity.com/packages/audio/sound-fx/the-complete-ui-sound-effects-library-324429) | Celeris Lab | 効果音 |
| [Pixel Art City Backgrounds](https://assetstore.unity.com/packages/2d/environments/pixel-art-city-backgrounds-203049) | Eder | マップ・バトルの背景 |

フォント：[DotGothic16](https://fonts.google.com/specimen/DotGothic16)（SIL Open Font License 1.1）

## 📄 ライセンス

© 2026 toriniku435. All rights reserved.
ソースコードは閲覧・学習目的で公開しています。
