using R3;
using UnityEngine;
using ToriStudio.MemoryRogue.Features.Palette;
using ToriStudio.MemoryRogue.Features.Run.Campaign;
using ToriStudio.MemoryRogue.Foundation.Views;

namespace ToriStudio.MemoryRogue.Window.EpisodeSelect.Views
{
    /// <summary>
    /// エピソードを選ぶウインドウ（EpisodeSelectWindow.prefab）。ボタンを上から並べ、遊べないものは押せない見た目にし（押されたら伝える）、
    /// クリアしたものには CLEAR の印と一番良いランクを出す。押されたこと・閉じたいことを伝えるだけ。
    /// </summary>
    public sealed class EpisodeSelectWindowView : ClosableWindowViewBase
    {
        [SerializeField] private CommonText _titleText;
        [SerializeField] private CommonButton[] _episodeButtons;
        [SerializeField] private CommonText[] _episodeLabels;
        // 未設定の要素があってもよい
        [SerializeField] private GameObject[] _clearMarks;
        [SerializeField] private CommonText[] _rankTexts;
        [SerializeField] private GamePalette _palette;

        private readonly Subject<int> _episodeClicked = new Subject<int>();
        public Observable<int> EpisodeClicked => _episodeClicked;

        private readonly Subject<int> _unavailableEpisodeClicked = new Subject<int>();
        public Observable<int> UnavailableEpisodeClicked => _unavailableEpisodeClicked;

        public int EpisodeCount => _episodeButtons.Length;

        protected override void OnInitializeWindow()
        {
            for (int i = 0; i < _episodeButtons.Length; i++)
            {
                int index = i;
                _episodeButtons[i].RegisterClick(() => HandleEpisode(index));
                _episodeButtons[i].DisabledClicked.Subscribe(_ => HandleUnavailableEpisode(index));
            }
        }

        public void SetTexts(string title, string close)
        {
            _titleText.SetText(title);
            SetCloseText(close);
        }

        public void ShowEpisode(int index, string label, bool available, CampaignRank? bestRank)
        {
            _episodeLabels[index].SetText(label);
            _episodeButtons[index].interactable = available;

            bool cleared = bestRank.HasValue;
            if (_clearMarks != null && index < _clearMarks.Length && _clearMarks[index] != null)
            {
                _clearMarks[index].SetActive(cleared);
            }
            if (_rankTexts == null || index >= _rankTexts.Length || _rankTexts[index] == null) return;
            _rankTexts[index].gameObject.SetActive(cleared);
            if (!cleared) return;
            _rankTexts[index].SetText(bestRank.Value.ToString());
            _rankTexts[index].color = _palette.GetColor(bestRank.Value);
        }

        // 閉じる途中の二度押しは伝えない
        private void HandleEpisode(int index)
        {
            if (IsOpen)
            {
                _episodeClicked.OnNext(index);
            }
        }

        private void HandleUnavailableEpisode(int index)
        {
            if (IsOpen)
            {
                _unavailableEpisodeClicked.OnNext(index);
            }
        }
    }
}
