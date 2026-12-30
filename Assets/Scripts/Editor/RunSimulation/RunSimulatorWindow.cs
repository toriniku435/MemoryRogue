using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using ToriStudio.MemoryRogue.Features.CardPacks;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Run;
using ToriStudio.MemoryRogue.Editor.BattleSimulation;
using ToriStudio.MemoryRogue.Editor.GameData;

namespace ToriStudio.MemoryRogue.Editor.RunSimulation
{
    /// <summary>
    /// ストーリーのシミュレータ（Tools > Story Simulator）。左で遊び方を決め、実行すると右に、通して遊んだ結果を出す。
    /// 計算は RunSimulationRunner に任せ、エディタを固めないよう1戦ずつ進める。1つ前の結果を残し、調整の前後を見比べられるようにする。
    /// </summary>
    internal sealed class RunSimulatorWindow : EditorWindow
    {
        private const string Locale = "ja";
        private const float ConditionPaneWidth = 360f;
        private const int MaxTrialCount = 10000;
        private const int DefaultMaxDefeats = 10;
        // エディタの1回の更新で計算に使う時間
        private const double SliceSeconds = 0.03;

        private static readonly Dictionary<RunSpendingPolicy, string> SpendingNames = new()
        {
            { RunSpendingPolicy.None, "使わない" },
            { RunSpendingPolicy.UpgradeFirst, "ユニット強化を優先" },
            { RunSpendingPolicy.PacksOnly, "チップだけを買う" },
            { RunSpendingPolicy.Alternate, "強化とチップを交互に" },
        };

        // 条件は、開き直しやドメインのリロードを越えて残す
        [SerializeField] private int _episodeIndex;
        [SerializeField] private RunSpendingPolicy _spending = RunSpendingPolicy.UpgradeFirst;
        [SerializeField] private CardPackData _pack;
        [SerializeField] private bool _spendsOnlyAfterDefeat;
        [SerializeField] private AutoDeckStyleData _deckStyle;
        [SerializeField] private int _maxDefeatsPerStage = DefaultMaxDefeats;
        [SerializeField] private int _trialCount = 100;
        [SerializeField] private int _baseSeed = 1;

        private RunBalance _balance;
        private VisualElement _packField;
        private Toggle _afterDefeatField;
        private Button _runButton;
        private ProgressBar _progressBar;
        private VisualElement _resultArea;

        private RunSimulationCondition _runningCondition;
        private string _runningDescription;
        private RunSimulationRunner _running;
        private RunSimulatorResultView.Run _previous;
        private RunSimulatorResultView.Run _latest;

        [MenuItem("Tools/Story Simulator")]
        internal static void Open()
        {
            var window = GetWindow<RunSimulatorWindow>();
            window.titleContent = new GUIContent("Story Simulator");
            window.minSize = new Vector2(1060f, 480f);
        }

        private void OnDisable()
        {
            Stop();
        }

        private void CreateGUI()
        {
            _balance = SimulatorElements.LoadAll<RunBalance>().FirstOrDefault();
            if (_balance == null || !PlayableEpisodes().Any())
            {
                rootVisualElement.Add(new HelpBox("ステージのあるエピソードを持つ RunBalance がありません", HelpBoxMessageType.Warning));
                return;
            }

            var root = new TwoPaneSplitView(0, ConditionPaneWidth, TwoPaneSplitViewOrientation.Horizontal);
            rootVisualElement.Add(root);
            root.Add(CreateConditionPane());
            root.Add(CreateResultPane());
            RefreshSpendingFields();
            RefreshRunButton();
            ShowResult();
        }

        private VisualElement CreateConditionPane()
        {
            var pane = new ScrollView(ScrollViewMode.Vertical);
            pane.contentContainer.style.paddingLeft = 6f;
            pane.contentContainer.style.paddingRight = 6f;

            var story = GameDataPanelElements.Section("ストーリー");
            var episodes = PlayableEpisodes().ToList();
            if (!episodes.Contains(_episodeIndex))
            {
                _episodeIndex = episodes[0];
            }
            var episode = new PopupField<int>("エピソード", episodes, _episodeIndex, DescribeEpisode, DescribeEpisode);
            episode.RegisterValueChangedCallback(change => _episodeIndex = change.newValue);
            story.Add(episode);
            var maxDefeats = SimulatorElements.NumberField(
                "諦めるまでの敗北",
                _maxDefeatsPerStage,
                1,
                value => _maxDefeatsPerStage = value);
            maxDefeats.tooltip = "同じステージでこの回数だけ負けたら、踏破できなかったことにして終える";
            story.Add(maxDefeats);
            pane.Add(story);

            var tokens = GameDataPanelElements.Section("トークンの使い方");
            var spendings = SpendingNames.Keys.ToList();
            var spending = new PopupField<RunSpendingPolicy>("使い方", spendings, _spending, NameOf, NameOf);
            spending.RegisterValueChangedCallback(change =>
            {
                _spending = change.newValue;
                RefreshSpendingFields();
            });
            tokens.Add(spending);
            _packField = CreatePackField();
            tokens.Add(_packField);
            _afterDefeatField = new Toggle("負けるまで使わない") { value = _spendsOnlyAfterDefeat };
            _afterDefeatField.tooltip = "そのステージで一度負けてから使う。トークンを残してスコアを狙う遊び方";
            _afterDefeatField.RegisterValueChangedCallback(change => _spendsOnlyAfterDefeat = change.newValue);
            tokens.Add(_afterDefeatField);
            tokens.Add(Note("使うのは戦闘の前ごと。強化は安い段から上げ、上げきったらチップを買う"));
            pane.Add(tokens);

            var deck = GameDataPanelElements.Section("デッキ");
            deck.Add(SimulatorElements.DeckStyleField(_deckStyle, style => _deckStyle = style));
            deck.Add(Note("ファーストビルドから始め、コマンドが増えるたびに、所持の全部から組み直す"));
            pane.Add(deck);
            return pane;
        }

        private VisualElement CreatePackField()
        {
            var packs = _balance.ShopPacks.Where(pack => pack != null).ToList();
            if (packs.Count == 0) return new VisualElement();

            if (!packs.Contains(_pack))
            {
                _pack = packs[0];
            }
            var field = new PopupField<CardPackData>("買うチップ", packs, _pack, NameOf, NameOf);
            field.RegisterValueChangedCallback(change => _pack = change.newValue);
            return field;
        }

        private void RefreshSpendingFields()
        {
            bool spends = _spending != RunSpendingPolicy.None;
            _packField.SetEnabled(spends);
            _afterDefeatField.SetEnabled(spends);
        }

        private VisualElement CreateResultPane()
        {
            var pane = new VisualElement();
            pane.style.paddingLeft = 6f;
            pane.style.paddingRight = 6f;

            var run = GameDataPanelElements.Section("実行");
            IntegerField trialCount = null;
            trialCount = SimulatorElements.NumberField("通して遊ぶ回数", _trialCount, 1, value =>
            {
                _trialCount = Mathf.Min(value, MaxTrialCount);
                trialCount.SetValueWithoutNotify(_trialCount);
            });
            run.Add(trialCount);
            var seed = SimulatorElements.NumberField("シード", _baseSeed, int.MinValue, value => _baseSeed = value);
            seed.tooltip = "運の種。同じ条件・同じシードなら、必ず同じ結果になる。調整の前後を比べるときは変えない";
            run.Add(seed);
            _runButton = new Button(ToggleRun);
            _runButton.style.height = 28f;
            run.Add(_runButton);
            _progressBar = new ProgressBar { lowValue = 0f, highValue = 1f };
            run.Add(_progressBar);
            pane.Add(run);

            var scroll = new ScrollView(ScrollViewMode.Vertical);
            scroll.style.flexGrow = 1f;
            scroll.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            _resultArea = scroll.contentContainer;
            pane.Add(scroll);
            return pane;
        }

        private void ToggleRun()
        {
            if (_running != null)
            {
                Stop();
                return;
            }

            _runningCondition = new RunSimulationCondition(
                _balance,
                _episodeIndex,
                _spending,
                _pack,
                _spendsOnlyAfterDefeat,
                _deckStyle,
                _maxDefeatsPerStage,
                _trialCount,
                _baseSeed);
            _runningDescription = DescribeCondition();
            _running = new RunSimulationRunner(_runningCondition);
            EditorApplication.update += Advance;
            RefreshRunButton();
        }

        private void Advance()
        {
            double until = EditorApplication.timeSinceStartup + SliceSeconds;
            try
            {
                while (!_running.IsFinished && EditorApplication.timeSinceStartup < until)
                {
                    _running.Advance();
                }
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                Stop();
                return;
            }

            if (_running.IsFinished)
            {
                Finish();
                return;
            }
            _progressBar.value = _running.Results.Count / (float)_runningCondition.TrialCount;
            _progressBar.title = $"{_running.Results.Count} / {_runningCondition.TrialCount}";
        }

        private void Finish()
        {
            _previous = _latest;
            _latest = new RunSimulatorResultView.Run(
                _runningDescription,
                _runningCondition.Stages.Select(stage => SimulatorElements.DescribeStage(stage, Locale)).ToList(),
                new RunSimulationReport(_running.Results, _runningCondition.Stages.Count));
            Stop();
            ShowResult();
        }

        private void Stop()
        {
            EditorApplication.update -= Advance;
            _running = null;
            if (_runButton != null)
            {
                RefreshRunButton();
            }
        }

        private void RefreshRunButton()
        {
            bool isRunning = _running != null;
            _runButton.text = isRunning ? "中止" : "実行";
            _progressBar.style.display = isRunning ? DisplayStyle.Flex : DisplayStyle.None;
        }

        private void ShowResult()
        {
            _resultArea.Clear();
            _resultArea.Add(RunSimulatorResultView.Create(_latest, _previous));
        }

        private string DescribeCondition()
        {
            string spending = NameOf(_spending);
            if (_spending != RunSpendingPolicy.None)
            {
                spending += $"（{NameOf(_pack)}{(_spendsOnlyAfterDefeat ? "、負けるまで使わない" : "")}）";
            }
            return $"{DescribeEpisode(_episodeIndex)}  {spending}  おまかせの癖: {SimulatorElements.NameOf(_deckStyle)}  "
                + $"{_maxDefeatsPerStage}敗で諦める  {_trialCount}回  シード {_baseSeed}";
        }

        private IEnumerable<int> PlayableEpisodes()
        {
            return Enumerable.Range(0, _balance.EpisodeCount).Where(_balance.HasEpisode);
        }

        private string DescribeEpisode(int index) => $"エピソード{index + 1}";

        private string NameOf(RunSpendingPolicy spending) => SpendingNames[spending];

        private string NameOf(CardPackData pack)
        {
            if (pack == null) return "（なし）";
            return GameDataLocalizedText.Read(Locale, CardPackTextHelper.NameTable, pack.Id).Text;
        }

        private Label Note(string text)
        {
            var note = GameDataPanelElements.Text(text);
            note.style.opacity = 0.6f;
            return note;
        }
    }
}
