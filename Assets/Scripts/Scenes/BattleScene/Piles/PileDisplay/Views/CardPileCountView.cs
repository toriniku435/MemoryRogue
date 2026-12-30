using R3;
using UnityEngine;
using UnityEngine.EventSystems;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Common.PackageImpl.SoundPlayback;
using ToriStudio.MemoryRogue.Common.Views;

namespace ToriStudio.MemoryRogue.BattleScene.Piles
{
    /// <summary>
    /// 山札・捨て札・パージの見出しと枚数の表示と、クリックを流すこと。文字列は Presenter が決める。
    /// SetClickable で押せるようにするまでは、クリックしても何も起きない（音も鳴らさない）。
    /// </summary>
    public sealed class CardPileCountView : ManagedComponentBase, IPointerClickHandler
    {
        [SerializeField] private CommonText _labelText;
        [SerializeField] private CommonText _countText;

        private bool _isClickable;

        private readonly Subject<Unit> _clicked = new Subject<Unit>();
        public Observable<Unit> Clicked => _clicked;

        protected override void OnInitialize()
        {
        }

        public void SetClickable(bool isClickable)
        {
            _isClickable = isClickable;
        }

        public void SetLabel(string label)
        {
            _labelText.SetText(label);
        }

        public void SetCount(int count)
        {
            _countText.SetText(count.ToString());
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (!_isClickable) return;
            SePlayer.PlaySe(SeId.Click);
            _clicked.OnNext(Unit.Default);
        }
    }
}
