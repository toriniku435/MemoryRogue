using R3;
using UnityEngine;
using ToriStudio.MemoryRogue.Common.PackageImpl.SoundPlayback;
using ToriStudio.MemoryRogue.Common.Views;
using ToriStudio.MemoryRogue.Common.VisualMotion;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Palette;
using ToriStudio.MemoryRogue.Features.Run;

namespace ToriStudio.MemoryRogue.Window.Reward.Views
{
    /// <summary>
    /// 戦闘から戻ってきたときの報酬ウインドウ（StageRewardWindow.prefab）。勝てばカードが開いてトークンが数え上がり、
    /// 負ければバックアップブーストのトークンだけが数え上がる。演出は背面のクリックで飛ばせ、受け取るボタンは演出の後に出す。
    /// 開くのは画面が見えてから（呼ぶ側の仕事）。押されたことを伝えるだけで、閉じた後のことは Presenter が決める。
    /// </summary>
    public sealed class StageRewardView : WindowViewBase
    {
        // ウインドウの後ろの暗い板
        [SerializeField] private ClickArea _skipArea;
        [SerializeField] private RectTransform _window;

        [SerializeField] private CommonText _decoText;
        [SerializeField] private CommonText _detailText;
        [SerializeField] private CommonText _titleText;
        [SerializeField] private CommonText _messageText;

        [SerializeField] private CardView _cardView;

        [Header("トークン")]
        [SerializeField] private RectTransform _tokenPanel;
        [SerializeField] private CommonText _tokenLabel;
        [SerializeField] private TokenCounterView _tokenCounter;
        [SerializeField] private CommonText _totalText;

        [SerializeField] private CommonButton _claimButton;
        [SerializeField] private CommonText _claimLabel;

        [SerializeField] private RewardRevealMotion _reveal;
        [SerializeField] private GamePalette _palette;

        [Header("色")]
        [SerializeField] private Color _victoryTitleColor = new Color(1f, 0.9f, 0f, 1f);
        [SerializeField] private Color _defeatTitleColor = new Color(0f, 0.94f, 1f, 1f);
        [SerializeField] private Color _victoryDecoColor = new Color(0f, 0.94f, 1f, 1f);
        [SerializeField] private Color _defeatDecoColor = new Color(1f, 0.18f, 0.77f, 1f);

        [Header("並べ方")]
        [SerializeField] private Vector2 _victoryWindowSize = new Vector2(1080f, 760f);
        [SerializeField] private Vector2 _defeatWindowSize = new Vector2(900f, 640f);
        [SerializeField] private Vector2 _cardPosition = new Vector2(-220f, -30f);
        [SerializeField] private Vector2 _tokenPositionBesideCard = new Vector2(230f, -30f);
        [SerializeField] private Vector2 _tokenPositionAlone = new Vector2(0f, -30f);

        [Header("間合い")]
        [SerializeField][Min(0f)] private float _openDelay = 0.2f;
        // 枠が開き切るのを待つ
        [SerializeField][Min(0f)] private float _revealDelay = 0.25f;
        [SerializeField][Min(0f)] private float _countDelay = 0.4f;

        /// <summary>演出の段階。</summary>
        private enum Phase { Idle, WaitForScreen, Sequence, Done }

        private Phase _phase;
        private float _time;
        private float _openAt;
        private bool _revealed;
        private bool _countStarted;
        private StageReward _reward;
        private bool _hasCard;

        private readonly Subject<Unit> _claimClicked = new Subject<Unit>();
        public Observable<Unit> ClaimClicked => _claimClicked;

        protected override void OnInitialize()
        {
            _claimButton.RegisterClick(HandleClaim);
            _skipArea.Clicked.Subscribe(_ => Skip());
        }

        protected override void OnUpdate()
        {
            float dt = MotionTimeHelper.Cap(Time.unscaledDeltaTime);

            if (_phase == Phase.WaitForScreen)
            {
                if (_openAt < 0f)
                {
                    _openAt = _time + _openDelay;
                }
                _time += dt;
                if (_time < _openAt) return;

                PlayOpen();
                _phase = Phase.Sequence;
                _time = 0f;
                return;
            }

            if (_phase == Phase.Idle) return;

            _time += dt;
            _reveal.SpinRays(_time);

            if (_phase == Phase.Sequence)
            {
                if (!_revealed && _time >= _revealDelay)
                {
                    _revealed = true;
                    SePlayer.PlaySe(_reward.IsVictory ? SeId.Reward : SeId.BackupBoost);
                }
                if (_revealed)
                {
                    ApplyReveal(_time - _revealDelay);
                }

                if (!_countStarted && _time >= _revealDelay + _countDelay)
                {
                    _countStarted = true;
                    _tokenCounter.CountTo(_reward.Tokens, FinishSequence);
                }
            }

            if (_phase == Phase.Done)
            {
                _reveal.ApplyIdle(_time);
            }
        }

        protected override void OnClosing()
        {
            _phase = Phase.Idle;
        }

        // 文字は言語が変わったときに引き直せるよう、SetTexts で別に渡す
        public void Open(StageReward reward, string detail, int totalAfter)
        {
            _reward = reward;
            bool hasCard = reward.IsVictory && reward.Card != null;
            _hasCard = hasCard;

            _decoText.SetText(reward.IsVictory ? "// ACCESS GRANTED  ::  LOOT DECRYPTED" : "// CONNECTION LOST  ::  BACKUP BOOST");
            _decoText.color = reward.IsVictory ? _victoryDecoColor : _defeatDecoColor;
            _titleText.color = reward.IsVictory ? _victoryTitleColor : _defeatTitleColor;
            _detailText.SetText(detail);
            _window.sizeDelta = hasCard ? _victoryWindowSize : _defeatWindowSize;

            if (hasCard)
            {
                _cardView.SetCardData(reward.Card);
            }
            _reveal.Prepare(
                hasCard,
                reward.IsVictory,
                hasCard ? _palette.GetColor(reward.Card.Rarity) : Color.clear,
                _cardPosition,
                hasCard ? _cardPosition : _tokenPositionAlone);
            _tokenPanel.anchoredPosition = hasCard ? _tokenPositionBesideCard : _tokenPositionAlone;
            _totalText.SetText($"TOTAL  {totalAfter}");

            _tokenCounter.SetValue(0);
            _claimButton.gameObject.SetActive(false);
            _revealed = false;
            _countStarted = false;
            ApplyReveal(0f);

            _phase = Phase.WaitForScreen;
            _time = 0f;
            _openAt = -1f;
        }

        public void SetTexts(string title, string message, string tokenLabel, string claimLabel)
        {
            _titleText.SetText(title);
            _messageText.SetText(message);
            _tokenLabel.SetText(tokenLabel);
            _claimLabel.SetText(claimLabel);
        }

        public void RefreshCard()
        {
            if (_hasCard && _cardView.CardData != null)
            {
                _cardView.SetCardData(_cardView.CardData);
            }
        }

        // カードの中身は現れ始めてから見せる
        private void ApplyReveal(float t)
        {
            _cardView.SetActive(t > 0f);
            _reveal.ApplyReveal(t);
        }

        private void Skip()
        {
            if (_phase != Phase.Sequence) return;
            SePlayer.PlaySe(SeId.Click);
            if (!_revealed)
            {
                _revealed = true;
                SePlayer.PlaySe(_reward.IsVictory ? SeId.Reward : SeId.BackupBoost);
            }
            _cardView.SetActive(true);
            _reveal.ApplyRevealed();
            if (!_countStarted)
            {
                _countStarted = true;
                _tokenCounter.CountTo(_reward.Tokens, FinishSequence);
            }
            _tokenCounter.Finish();
        }

        private void FinishSequence()
        {
            if (_phase != Phase.Sequence) return;
            _phase = Phase.Done;
            _claimButton.gameObject.SetActive(true);
        }

        // 閉じる途中の二度押しは伝えない
        private void HandleClaim()
        {
            if (IsOpen && _phase == Phase.Done)
            {
                _claimClicked.OnNext(Unit.Default);
            }
        }
    }
}
