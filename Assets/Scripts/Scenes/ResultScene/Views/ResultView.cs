using System.Text;
using R3;
using UnityEngine;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Common.PackageImpl.SoundPlayback;
using ToriStudio.MemoryRogue.Common.Views;
using ToriStudio.MemoryRogue.Common.VisualMotion;
using ToriStudio.MemoryRogue.Features.Palette;
using ToriStudio.MemoryRogue.Features.Run.Campaign;

namespace ToriStudio.MemoryRogue.ResultScene.Views
{
    /// <summary>
    /// リザルトの演出（内訳 → スコアの数え上げ → ランクのデコード → 「タイトルへ」）。成績は受け取って見せるだけで、計算はしない。
    /// ランクが高いほど豪華にし（TierOf の4段階）、チャレンジは到達した階層をランクの代わりにデコードする。
    /// クリックで飛ばせるのはデコードの手前まで。動き出すのは StartShowing（覆いが外れた）の後。
    /// </summary>
    public sealed class ResultView : ManagedComponentBase
    {
        private const string RankScrambleChars = "EDCBAS#%&/<>01";
        private const string NumberScrambleChars = "0123456789#%&/<>";

        [SerializeField] private ClickArea _skipArea;

        [Header("内訳")]
        [SerializeField] private CanvasGroup _tokenRow;
        [SerializeField] private CommonText _tokenCountText;
        [SerializeField] private CommonText _tokenPointsText;
        [SerializeField] private CanvasGroup _backupRow;
        [SerializeField] private CommonText _backupCountText;
        [SerializeField] private CommonText _backupPointsText;
        [SerializeField] private CanvasGroup _scoreRow;
        [SerializeField] private TokenCounterView _scoreCounter;

        [Header("ランク")]
        [SerializeField] private CommonText _rankText;
        [SerializeField] private CommonText _rankGhostCyan;
        [SerializeField] private CommonText _rankGhostMagenta;
        [SerializeField] private RankDecodeMotion _rankMotion = new RankDecodeMotion();
        [SerializeField] private RowSlideMotion _rowSlide = new RowSlideMotion();

        [SerializeField] private GamePalette _palette;
        [SerializeField] private GameObject _backButton;
        [SerializeField] private Color _newRecordColor = new Color(1f, 0.9f, 0f, 1f);

        [Header("間合い")]
        [SerializeField][Min(0f)] private float _startDelay = 0.3f;
        [SerializeField][Min(0f)] private float _rowInterval = 0.35f;

        /// <summary>演出の段階。</summary>
        private enum Phase { Idle, WaitForScreen, Rows, Counting, Suspense, Decode, Settle, Done }

        private Phase _phase;
        // Play は組み立てのときに呼ばれるので、数え始めるのは見えてから
        private bool _isShown;
        private float _time;
        private float _phaseTime;
        private float _revealedTime = -1f;
        private float _scoreRowTime = -1f;
        private string _rankString;
        private Color _rankColor;
        private string _scrambleChars = RankScrambleChars;
        private int _tier;
        private int _score;
        private bool _hasScore;
        private bool _tapToContinue;
        private readonly StringBuilder _scramble = new StringBuilder();

        private readonly Subject<Unit> _tappedAfterFinished = new Subject<Unit>();
        public Observable<Unit> TappedAfterFinished => _tappedAfterFinished;

        protected override void OnInitialize()
        {
            _skipArea.Clicked.Subscribe(_ => Skip());
            _rankMotion.Bind(_rankText, _rankGhostCyan, _rankGhostMagenta);
        }

        protected override void OnUpdate()
        {
            float dt = MotionTimeHelper.Cap(Time.unscaledDeltaTime);

            if (_phase == Phase.WaitForScreen)
            {
                if (!_isShown) return;
                _time += dt;
                if (_time < _startDelay) return;
                EnterPhase(Phase.Rows);
            }

            if (_phase == Phase.Idle) return;
            _phaseTime += dt;

            switch (_phase)
            {
                case Phase.Rows:
                    SetRow(_tokenRow, _phaseTime);
                    SetRow(_backupRow, _phaseTime - _rowInterval);
                    if (_phaseTime >= _rowInterval * 2f)
                    {
                        StartCounting();
                    }
                    break;
                case Phase.Suspense:
                    _rankMotion.ApplySuspense(_phaseTime);
                    if (_rankMotion.IsSuspenseDone(_phaseTime, _tier))
                    {
                        StartDecode();
                    }
                    break;
                case Phase.Decode:
                    UpdateDecode(_phaseTime);
                    if (_rankMotion.IsDecodeDone(_phaseTime, _tier))
                    {
                        Reveal();
                    }
                    break;
                case Phase.Settle:
                    if (_rankMotion.IsSettled(_phaseTime))
                    {
                        Finish();
                    }
                    break;
            }

            // スコア0なら数え上げが一瞬で終わるので、段階とは別に出す
            if (_scoreRowTime >= 0f)
            {
                _scoreRowTime += dt;
                SetRow(_scoreRow, _scoreRowTime);
            }

            if (_revealedTime >= 0f)
            {
                _revealedTime += dt;
                _rankMotion.ApplyAfterReveal(_revealedTime, _tier, _rankColor);
            }
        }

        public void StartShowing()
        {
            _isShown = true;
        }

        public void Play(CampaignResult result)
        {
            _rankString = result.Rank.ToString();
            _rankColor = _palette.GetColor(result.Rank);
            _scrambleChars = RankScrambleChars;
            _tier = TierOf(result.Rank);
            _score = result.Score;
            _hasScore = true;
            _tapToContinue = false;

            _tokenCountText.SetText(result.RemainingTokens.ToString());
            _tokenPointsText.SetText($"+{result.TokenPoints}");
            _backupCountText.SetText(result.BackupBoostCount.ToString());
            _backupPointsText.SetText(result.BackupPenalty > 0 ? $"-{result.BackupPenalty}" : "0");
            _backupPointsText.color = _tokenPointsText.color;

            Begin();
        }

        public void PlayChallenge(
            int reachedLayer,
            int clearedLayers,
            int bestLayer,
            bool isNewRecord,
            string newRecordLabel)
        {
            _rankString = reachedLayer.ToString("00");
            _tier = ChallengeTierOf(reachedLayer);
            _rankColor = _palette.GetColor(ChallengeRankOf(_tier));
            _scrambleChars = NumberScrambleChars;
            _score = 0;
            _hasScore = false;
            _tapToContinue = true;

            _tokenCountText.SetText(Mathf.Max(0, clearedLayers).ToString());
            _tokenPointsText.SetText("");
            _backupCountText.SetText($"LAYER {bestLayer:00}");
            _backupPointsText.SetText(isNewRecord ? newRecordLabel : "");
            _backupPointsText.color = _newRecordColor;

            Begin();
        }

        public int ChallengeTierOf(int reachedLayer)
        {
            return Mathf.Clamp((reachedLayer - 1) / 10, 0, 3);
        }

        public int TierOf(CampaignRank rank)
        {
            if (rank >= CampaignRank.SS) return 3;
            if (rank >= CampaignRank.A) return 2;
            if (rank >= CampaignRank.C) return 1;
            return 0;
        }

        private void Begin()
        {
            _scoreRow.gameObject.SetActive(_hasScore);
            SetRow(_tokenRow, 0f);
            SetRow(_backupRow, 0f);
            SetRow(_scoreRow, 0f);
            _scoreCounter.SetValue(0);
            SetRankText(_rankString);
            _rankMotion.Hide(_rankColor);
            _backButton.SetActive(false);
            _skipArea.gameObject.SetActive(true);

            _phase = Phase.WaitForScreen;
            _time = 0f;
            _revealedTime = -1f;
            _scoreRowTime = -1f;
        }

        private void EnterPhase(Phase phase)
        {
            _phase = phase;
            _phaseTime = 0f;
        }

        private void StartCounting()
        {
            if (!_hasScore)
            {
                EnterPhase(Phase.Suspense);
                return;
            }
            EnterPhase(Phase.Counting);
            if (_scoreRowTime < 0f)
            {
                _scoreRowTime = 0f;
            }
            _scoreCounter.CountTo(_score, () => EnterPhase(Phase.Suspense));
        }

        private void StartDecode()
        {
            EnterPhase(Phase.Decode);
            _rankMotion.StartDecode(_rankColor);
            SePlayer.PlaySe(SeId.RankReveal);
        }

        private void UpdateDecode(float t)
        {
            var frame = _rankMotion.ApplyDecode(t, _tier, _rankString.Length);
            SetRankText(TextScrambleHelper.DecodeLocked(
                _rankString,
                frame.Locked,
                frame.Step,
                _scrambleChars,
                _scramble));
        }

        private void Reveal()
        {
            SetRankText(_rankString);
            _rankMotion.ApplyRevealed(_tier, _rankColor);
            _revealedTime = 0f;
            SePlayer.PlaySe(_tier >= 2 ? SeId.Reward : SeId.Confirm);
            EnterPhase(Phase.Settle);
        }

        // ランクが現れる瞬間は見せるので、溜めまでしか飛ばさない
        private void Skip()
        {
            switch (_phase)
            {
                case Phase.Done:
                    if (_tapToContinue)
                    {
                        _tappedAfterFinished.OnNext(Unit.Default);
                    }
                    break;
                case Phase.WaitForScreen:
                case Phase.Rows:
                case Phase.Counting:
                case Phase.Suspense:
                    SePlayer.PlaySe(SeId.Click);
                    SetRow(_tokenRow, _rowSlide.Duration);
                    SetRow(_backupRow, _rowSlide.Duration);
                    _scoreRowTime = _rowSlide.Duration;
                    SetRow(_scoreRow, _rowSlide.Duration);
                    _scoreCounter.CountTo(_score);
                    _scoreCounter.Finish();
                    StartDecode();
                    break;
            }
        }

        private void Finish()
        {
            _phase = Phase.Done;
            // チャレンジはタップでタイトルへ戻れるように、画面全体のクリックを受けたままにする
            _skipArea.gameObject.SetActive(_tapToContinue);
            _backButton.SetActive(true);
        }

        private void SetRankText(string text)
        {
            _rankText.SetText(text);
            _rankGhostCyan.SetText(text);
            _rankGhostMagenta.SetText(text);
        }

        private void SetRow(CanvasGroup row, float elapsed)
        {
            float before = row.alpha;
            _rowSlide.Apply(row, elapsed);
            if (before <= 0f && row.alpha > 0f)
            {
                SePlayer.PlaySe(SeId.TokenTick);
            }
        }

        // 階層にランクは無いので、段ごとに近いランクの色を借りる
        private CampaignRank ChallengeRankOf(int tier)
        {
            return tier switch
            {
                0 => CampaignRank.D,
                1 => CampaignRank.B,
                2 => CampaignRank.S,
                _ => CampaignRank.SSS,
            };
        }
    }
}
