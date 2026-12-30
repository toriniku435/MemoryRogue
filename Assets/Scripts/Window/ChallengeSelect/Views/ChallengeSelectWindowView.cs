using R3;
using UnityEngine;
using ToriStudio.MemoryRogue.Foundation.Views;

namespace ToriStudio.MemoryRogue.Window.ChallengeSelect.Views
{
    /// <summary>
    /// チャレンジを選ぶウインドウ（ChallengeSelectWindow.prefab）。ボタンを ChallengeCatalog の順に並べ、
    /// 踏破の印か最高到達階層（LAYER 37）を添える。押されたものを何番目かで伝えるだけ。
    /// </summary>
    public sealed class ChallengeSelectWindowView : ClosableWindowViewBase
    {
        [SerializeField] private CommonText _titleText;
        [SerializeField] private CommonButton[] _challengeButtons;
        [SerializeField] private CommonText[] _challengeLabels;
        // 未設定の要素があってもよい
        [SerializeField] private GameObject[] _clearMarks;
        // エンドレスのボタンにだけあればよい
        [SerializeField] private GameObject[] _bestLayerMarks;
        [SerializeField] private CommonText[] _bestLayerTexts;

        private readonly Subject<int> _challengeClicked = new Subject<int>();
        public Observable<int> ChallengeClicked => _challengeClicked;

        public int ButtonCount => _challengeButtons.Length;

        protected override void OnInitializeWindow()
        {
            for (int i = 0; i < _challengeButtons.Length; i++)
            {
                int index = i;
                _challengeButtons[i].RegisterClick(() => HandleChallenge(index));
            }
        }

        public void SetTexts(string title, string close)
        {
            _titleText.SetText(title);
            SetCloseText(close);
        }

        public void SetChallenge(int index, string label, bool cleared, int bestLayer)
        {
            bool showBest = label != null && bestLayer > 0;
            if (_bestLayerMarks != null && index < _bestLayerMarks.Length && _bestLayerMarks[index] != null)
            {
                _bestLayerMarks[index].SetActive(showBest);
            }
            if (showBest && _bestLayerTexts != null && index < _bestLayerTexts.Length && _bestLayerTexts[index] != null)
            {
                _bestLayerTexts[index].SetText($"LAYER {bestLayer:00}");
            }

            if (index < 0 || index >= _challengeButtons.Length) return;
            _challengeButtons[index].gameObject.SetActive(label != null);
            if (label != null)
            {
                _challengeLabels[index].SetText(label);
            }
            if (_clearMarks != null && index < _clearMarks.Length && _clearMarks[index] != null)
            {
                _clearMarks[index].SetActive(label != null && cleared);
            }
        }

        // 閉じる途中の二度押しは伝えない
        private void HandleChallenge(int index)
        {
            if (IsOpen)
            {
                _challengeClicked.OnNext(index);
            }
        }
    }
}
