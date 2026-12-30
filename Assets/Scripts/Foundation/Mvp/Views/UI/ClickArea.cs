using R3;
using UnityEngine.EventSystems;
using ToriStudio.Framework2D.VContainer;

namespace ToriStudio.MemoryRogue.Foundation.Views
{
    /// <summary>
    /// クリックされたことを知らせるだけの領域（ウインドウの背面など）。
    /// 受け取るには同じオブジェクトに raycastTarget の Graphic が要る。
    /// </summary>
    public sealed class ClickArea : ManagedComponentBase, IPointerClickHandler
    {
        private readonly Subject<Unit> _clicked = new Subject<Unit>();
        public Observable<Unit> Clicked => _clicked;

        protected override void OnInitialize()
        {
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            _clicked.OnNext(Unit.Default);
        }
    }
}
