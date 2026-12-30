using UnityEngine;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Foundation.Views;
using ToriStudio.MemoryRogue.Foundation.VisualMotion;

namespace ToriStudio.MemoryRogue.BattleScene.Units
{
    /// <summary>
    /// ダメージ・回復量と原因を浮かび上がらせて消す数字。動きは FloatingNumberMotion に任せる。
    /// 再生が終わると自分で非アクティブになり、呼び出し元が使い回す。
    /// </summary>
    public sealed class BattleFloatingNumberView : ManagedComponentBase
    {
        [SerializeField] private CommonText _text;
        // 未設定なら数字だけ
        [SerializeField] private CommonText _causeText;
        // どんな背景の上でも読めるよう、原因の文字を暗いタグに載せる
        [SerializeField] private CanvasGroup _causeTag;
        [SerializeField] private FloatingNumberMotion _motion = new FloatingNumberMotion();

        public bool IsPlaying => gameObject.activeSelf;

        protected override void OnInitialize()
        {
            _motion.Bind((RectTransform)transform, _text, _causeText, _causeTag);
        }

        protected override void OnUpdate()
        {
            if (_motion.Tick(Time.deltaTime))
            {
                gameObject.SetActive(false);
            }
        }

        public void Play(string text, string cause, Color color, Vector2 startPosition)
        {
            _text.SetText(text);
            if (_causeText != null)
            {
                bool hasCause = !string.IsNullOrEmpty(cause);
                var causeObject = _causeTag != null ? _causeTag.gameObject : _causeText.gameObject;
                causeObject.SetActive(hasCause);
                if (hasCause)
                {
                    _causeText.SetText(cause);
                }
            }
            gameObject.SetActive(true);
            _motion.Start(color, startPosition);
        }
    }
}
