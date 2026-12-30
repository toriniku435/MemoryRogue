using System;
using UnityEngine;

namespace ToriStudio.Tutorials
{
    /// <summary>
    /// チュートリアルの1手。何を強調し（目印の ID）、何を言い（文言のキー）、何で次へ進むか。
    /// 位置も文言も持たず、その時点の目印の位置と ITutorialTextSource から引く。文言のキーが空の手は、何も出さずに出来事を待つだけ。
    /// 手順のアセットはゲームが持ち、この型の配列をそのまま保存する（フィールド名を変えると保存した手順が読めなくなる）。
    /// </summary>
    [Serializable]
    public sealed class TutorialStep
    {
        // TutorialAnchor の ID か、「HandCard:Attack」のような動的な目印。空なら強調しない
        [SerializeField] private string _anchorId;

        // 空なら何も出さずに待つだけの手
        [SerializeField] private string _textKey;

        [SerializeField] private TutorialBubbleSide _bubbleSide = TutorialBubbleSide.Auto;
        [SerializeField] private TutorialAdvance _advance = TutorialAdvance.Click;

        // _advance が Event のとき
        [SerializeField] private string _eventName;

        public string AnchorId => _anchorId;
        public string TextKey => _textKey;
        public TutorialBubbleSide BubbleSide => _bubbleSide;
        public TutorialAdvance Advance => _advance;
        public string EventName => _eventName;

        public bool HasText => !string.IsNullOrEmpty(_textKey);
        public bool HasAnchor => !string.IsNullOrEmpty(_anchorId);

        public TutorialStep() { }

        public TutorialStep(
            string anchorId,
            string textKey,
            TutorialAdvance advance = TutorialAdvance.Click,
            string eventName = null,
            TutorialBubbleSide bubbleSide = TutorialBubbleSide.Auto)
        {
            _anchorId = anchorId;
            _textKey = textKey;
            _advance = advance;
            _eventName = eventName;
            _bubbleSide = bubbleSide;
        }
    }
}
