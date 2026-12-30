using UnityEngine;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Foundation.Views;

namespace ToriStudio.MemoryRogue.Window.BattlePile.Views
{
    /// <summary>
    /// 捨て札・パージの中身の一覧ウインドウ（BattlePileWindow.prefab）。左にカードの一覧、右に拡大表示。
    /// どちらの山かは Presenter が決めて文字を渡し、ここは閉じたいことを伝えるだけ。
    /// </summary>
    public sealed class BattlePileWindowView : ClosableWindowViewBase
    {
        [SerializeField] private CommonText _decoText;
        [SerializeField] private CommonText _titleText;
        [SerializeField] private CommonText _headerText;
        [SerializeField] private CommonText _countText;
        [SerializeField] private CommonScrollList _list;
        [SerializeField] private CardListDetailView _detail;

        public CommonScrollList List => _list;
        public CardListDetailView Detail => _detail;

        public void SetTexts(string deco, string title, string header, string close)
        {
            _decoText.SetText(deco);
            _titleText.SetText(title);
            _headerText.SetText(header);
            SetCloseText(close);
        }

        public void SetCount(string count)
        {
            _countText.SetText(count);
        }

        public override void Open()
        {
            base.Open();
            _list.FitColumnsToWidth();
        }
    }
}
