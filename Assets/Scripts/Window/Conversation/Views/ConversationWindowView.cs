using R3;
using UnityEngine;
using ToriStudio.MemoryRogue.Common.PackageImpl.SoundPlayback;
using ToriStudio.MemoryRogue.Common.Views;
using ToriStudio.MemoryRogue.Common.VisualMotion;

namespace ToriStudio.MemoryRogue.Window.Conversation.Views
{
    /// <summary>
    /// 会話のウインドウ（ConversationWindow.prefab）。画面の下のテキストボックスに台詞を1文字ずつ出し、
    /// クリックで、出している途中なら全文を出し、出し終えていれば進みたいことを伝える。進めるのは Presenter。
    /// </summary>
    public sealed class ConversationWindowView : WindowViewBase
    {
        [SerializeField] private ClickArea _backgroundArea;
        [SerializeField] private ClickArea _boxArea;
        [SerializeField] private CommonText _speakerText;
        [SerializeField] private CommonText _bodyText;
        [SerializeField] private CommonText _nextHint;
        [SerializeField] private TypewriterMotion _typing = new TypewriterMotion();
        [SerializeField] private HintPulseMotion _hint = new HintPulseMotion();

        private readonly Subject<Unit> _advanceRequested = new Subject<Unit>();
        public Observable<Unit> AdvanceRequested => _advanceRequested;

        public bool IsTyping => _typing.IsTyping;

        protected override void OnInitialize()
        {
            _backgroundArea.Clicked.Subscribe(_ => HandleClicked());
            _boxArea.Clicked.Subscribe(_ => HandleClicked());
            _hint.Bind(_nextHint);
        }

        // 処理落ちで飛ばないよう、実時間で進めて1フレームの上限を付ける
        protected override void OnUpdate()
        {
            if (!Dialog.gameObject.activeSelf) return;
            float dt = MotionTimeHelper.Cap(Time.unscaledDeltaTime);

            if (IsTyping)
            {
                _typing.Tick(dt);
                _bodyText.maxVisibleCharacters = _typing.VisibleCount;
                return;
            }

            if (!_nextHint.gameObject.activeSelf)
            {
                _nextHint.gameObject.SetActive(true);
                _hint.Restart();
            }
            _hint.Tick(dt);
        }

        public void SetHint(string hint)
        {
            _nextHint.SetText(hint);
        }

        public void Open()
        {
            PlayOpen();
        }

        public void ShowLine(string speaker, string text)
        {
            _speakerText.SetText(speaker ?? "");
            _speakerText.gameObject.SetActive(!string.IsNullOrEmpty(speaker));
            _bodyText.SetText(text ?? "");
            _bodyText.ForceMeshUpdate();
            _typing.Start(_bodyText.textInfo.characterCount);
            _bodyText.maxVisibleCharacters = 0;
            _nextHint.gameObject.SetActive(false);
        }

        public void CompleteTyping()
        {
            _typing.Complete();
            _bodyText.maxVisibleCharacters = _typing.VisibleCount;
        }

        private void HandleClicked()
        {
            if (!IsOpen) return;
            if (IsTyping)
            {
                CompleteTyping();
                return;
            }
            SePlayer.PlaySe(SeId.Click);
            _advanceRequested.OnNext(Unit.Default);
        }
    }
}
