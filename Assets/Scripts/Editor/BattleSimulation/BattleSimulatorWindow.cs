using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Run;
using ToriStudio.MemoryRogue.Editor.GameData;

namespace ToriStudio.MemoryRogue.Editor.BattleSimulation
{
    /// <summary>
    /// 戦闘のシミュレータ（Tools > Battle Simulator）。左で条件を入れ、実行すると右に結果を出す。
    /// 計算は BattleSimulationRunner に任せ、エディタを固めないよう少しずつ進める。1つ前の結果を残し、調整の前後を見比べられるようにする。
    /// </summary>
    internal sealed class BattleSimulatorWindow : EditorWindow
    {
        private const string Locale = "ja";
        private const float ConditionPaneWidth = 560f;
        private const int MaxTrialCount = 10000;
        // エディタの1回の更新で計算に使う時間
        private const double SliceSeconds = 0.03;

        // 条件は、開き直しやドメインのリロードを越えて残す
        [SerializeField] private List<CardData> _deck = new();
        [SerializeField] private BattleSimulatorAutoDeckInput _autoDeck = new();
        [SerializeField] private StageData _stage;
        [SerializeField] private int _maxHp;
        [SerializeField] private int _maxMemory;
        [SerializeField] private int _tokens;
        [SerializeField] private int _trialCount = 1000;
        [SerializeField] private int _baseSeed = 1;

        private RunBalance _balance;
        private BattleSimulatorPresetField _presetField;
        private Button _runButton;
        private Label _problem;
        private ProgressBar _progressBar;
        private VisualElement _resultArea;

        private BattleSimulationCondition _runningCondition;
        private string _runningDescription;
        private IEnumerator<BattleSimulationResult> _running;
        private List<BattleSimulationResult> _results;
        private BattleCardStats _cardStats;
        private BattleSimulatorResultView.Run _previous;
        private BattleSimulatorResultView.Run _latest;

        [MenuItem("Tools/Battle Simulator")]
        internal static void Open()
        {
            var window = GetWindow<BattleSimulatorWindow>();
            window.titleContent = new GUIContent("Battle Simulator");
            window.minSize = new Vector2(1060f, 480f);
        }

        private void OnDisable()
        {
            Stop();
        }

        private void CreateGUI()
        {
            _balance = SimulatorElements.LoadAll<RunBalance>().FirstOrDefault();
            FillDefaults();
            RebuildPanes();
        }

        // 欄は作ったときの値を見せるので、条件をまとめて入れ替えたら作り直す
        private void RebuildPanes()
        {
            rootVisualElement.Clear();
            var root = new TwoPaneSplitView(0, ConditionPaneWidth, TwoPaneSplitViewOrientation.Horizontal);
            rootVisualElement.Add(root);
            root.Add(CreateConditionPane());
            root.Add(CreateResultPane());
            HandleConditionChanged();
            ShowResult();
        }

        // 初めて開いたときだけ、ストーリーの始まりの能力にする
        private void FillDefaults()
        {
            if (_maxHp > 0) return;
            _maxHp = _balance != null ? _balance.StartMaxHp : 100;
            _maxMemory = _balance != null ? _balance.StartMaxMemory : 10;
            _tokens = _balance != null ? _balance.StartTokens : 0;
        }

        private VisualElement CreateConditionPane()
        {
            var pane = new ScrollView(ScrollViewMode.Vertical);
            pane.contentContainer.style.paddingLeft = 6f;
            pane.contentContainer.style.paddingRight = 6f;

            var preset = GameDataPanelElements.Section("保存した条件");
            _presetField = new BattleSimulatorPresetField(CreatePreset, Load);
            preset.Add(_presetField);
            pane.Add(preset);

            var stage = GameDataPanelElements.Section("ステージ");
            stage.Add(CreateStageField());
            pane.Add(stage);

            var unit = GameDataPanelElements.Section("ユニット");
            unit.Add(CreateNumberField("最大HP", _maxHp, 1, value => _maxHp = value));
            unit.Add(CreateNumberField("最大メモリー", _maxMemory, 0, value => _maxMemory = value));
            unit.Add(CreateNumberField("トークン", _tokens, 0, value => _tokens = value));
            pane.Add(unit);

            var deck = GameDataPanelElements.Section("デッキ");
            var deckField = new BattleSimulatorDeckField(_deck, _autoDeck, () => _balance);
            deckField.OnChanged += HandleConditionChanged;
            deck.Add(deckField);
            pane.Add(deck);
            return pane;
        }

        private VisualElement CreateStageField()
        {
            var stages = SimulatorElements.LoadAll<StageData>().OrderBy(stage => stage.name, StringComparer.Ordinal).ToList();
            if (_stage == null)
            {
                _stage = stages.FirstOrDefault();
            }
            var field = new PopupField<StageData>("相手", stages, _stage, DescribeStage, DescribeStage);
            field.RegisterValueChangedCallback(change =>
            {
                _stage = change.newValue;
                HandleConditionChanged();
            });
            return field;
        }

        private IntegerField CreateNumberField(string label, int value, int min, Action<int> onChanged)
        {
            return SimulatorElements.NumberField(label, value, min, fixedValue =>
            {
                onChanged.Invoke(fixedValue);
                HandleConditionChanged();
            });
        }

        private void HandleConditionChanged()
        {
            RefreshRunButton();
            _presetField.Refresh();
        }

        private BattleSimulationPreset CreatePreset(string name)
        {
            return new BattleSimulationPreset(name, _stage, _maxHp, _maxMemory, _tokens, _trialCount, _baseSeed, _deck);
        }

        private void Load(BattleSimulationPreset preset)
        {
            _stage = preset.Stage;
            _maxHp = preset.MaxHp;
            _maxMemory = preset.MaxMemory;
            _tokens = preset.Tokens;
            _trialCount = preset.TrialCount;
            _baseSeed = preset.BaseSeed;
            _deck.Clear();
            _deck.AddRange(preset.Deck);
            RebuildPanes();

            if (preset.Stage == null || preset.MissingCardCount > 0)
            {
                // 黙って別の条件で比べさせない
                ShowNotification(new GUIContent("保存した後に消えたステージかコマンドがあります。条件を確かめてください"));
            }
        }

        private VisualElement CreateResultPane()
        {
            var pane = new VisualElement();
            pane.style.paddingLeft = 6f;
            pane.style.paddingRight = 6f;

            var run = GameDataPanelElements.Section("実行");
            run.Add(CreateNumberField("試行回数", _trialCount, 1, value => _trialCount = Mathf.Min(value, MaxTrialCount)));
            var seed = CreateNumberField("シード", _baseSeed, int.MinValue, value => _baseSeed = value);
            seed.tooltip = "運の種。同じ条件・同じシードなら、必ず同じ結果になる。調整の前後を比べるときは変えない";
            run.Add(seed);
            _runButton = new Button(ToggleRun);
            _runButton.style.height = 28f;
            run.Add(_runButton);
            _problem = GameDataPanelElements.Text(string.Empty);
            run.Add(_problem);
            _progressBar = new ProgressBar { lowValue = 0f, highValue = 1f };
            run.Add(_progressBar);
            pane.Add(run);

            var scroll = new ScrollView(ScrollViewMode.Vertical);
            scroll.style.flexGrow = 1f;
            // 折り返さない目盛りの文字がはみ出すだけで、横に見るものは無い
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
            if (FindProblem() != null) return;

            _runningCondition = new BattleSimulationCondition(
                _deck,
                _stage.CreateEnemyLineup(),
                _stage.Strength,
                _maxHp,
                _maxMemory,
                _tokens,
                _trialCount,
                _baseSeed);
            _runningDescription = DescribeCondition();
            _results = new List<BattleSimulationResult>(_trialCount);
            _cardStats = new BattleCardStats();
            var runner = new BattleSimulationRunner(new OneTurnBattleAutoPlayer());
            runner.OnBattleStarting += _cardStats.Watch;
            _running = runner.Run(_runningCondition).GetEnumerator();
            EditorApplication.update += Advance;
            RefreshRunButton();
        }

        private void Advance()
        {
            double until = EditorApplication.timeSinceStartup + SliceSeconds;
            try
            {
                while (EditorApplication.timeSinceStartup < until)
                {
                    if (!_running.MoveNext())
                    {
                        Finish();
                        return;
                    }
                    _results.Add(_running.Current);
                }
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                Stop();
                return;
            }
            _progressBar.value = _results.Count / (float)_runningCondition.TrialCount;
            _progressBar.title = $"{_results.Count} / {_runningCondition.TrialCount}";
        }

        private void Finish()
        {
            _previous = _latest;
            _latest = new BattleSimulatorResultView.Run(
                _runningDescription,
                new BattleSimulationReport(_results),
                _runningCondition.Deck,
                _cardStats);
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
            string problem = FindProblem();
            _runButton.text = isRunning ? "中止" : "実行";
            _runButton.SetEnabled(isRunning || problem == null);
            _problem.text = problem ?? string.Empty;
            _problem.style.display = problem == null ? DisplayStyle.None : DisplayStyle.Flex;
            _progressBar.style.display = isRunning ? DisplayStyle.Flex : DisplayStyle.None;
        }

        // 問題が無ければ null
        private string FindProblem()
        {
            if (_stage == null || _stage.CreateEnemyLineup().Length == 0) return "敵のいるステージを選んでください";
            // 本編で保存できないデッキの勝率は、調整の参考にならない
            if (_deck.Count != DeckRule.MaxDeckSize)
            {
                return $"デッキを {DeckRule.MaxDeckSize} 枚にしてください（今は {_deck.Count} 枚）";
            }
            var over = _deck.GroupBy(card => card)
                .FirstOrDefault(group => !DeckRule.CanAddCopy(group.Key, group.Count() - 1));
            return over == null
                ? null
                : $"「{CardListParts.NameOf(over.Key, Locale)}」はデッキに {over.Key.MaxCopiesInDeck} 枚までです";
        }

        private void ShowResult()
        {
            _resultArea.Clear();
            _resultArea.Add(BattleSimulatorResultView.Create(_latest, _previous, Locale));
        }

        // 保存した条件のままなら、その名前も付ける
        private string DescribeCondition()
        {
            var preset = BattleSimulationPresetStore.instance.Presets.FindSameCondition(CreatePreset(string.Empty));
            string name = preset == null ? string.Empty : $"【{preset.Name}】";
            return $"{name}{DescribeStage(_stage)}  HP {_maxHp}  メモリー {_maxMemory}  "
                + $"デッキ {_deck.Count}枚  {_trialCount}戦  シード {_baseSeed}";
        }

        private string DescribeStage(StageData stage) => SimulatorElements.DescribeStage(stage, Locale);
    }
}
