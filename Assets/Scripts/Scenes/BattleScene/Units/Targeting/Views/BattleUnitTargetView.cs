using R3;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Foundation.VisualMotion;

namespace ToriStudio.MemoryRogue.BattleScene.Units
{
    /// <summary>
    /// カードの対象として選べるユニットの当たり判定領域。クリックを流し、選べる間と指されている間だけ色を変える。
    /// 選べるかどうかの判断は持たない。
    /// </summary>
    public sealed class BattleUnitTargetView : ManagedComponentBase, IPointerClickHandler
    {
        [SerializeField] private TargetHighlightMotion _highlight = new TargetHighlightMotion();

        private readonly Subject<Unit> _clicked = new Subject<Unit>();
        public Observable<Unit> Clicked => _clicked;

        protected override void OnInitialize()
        {
        }

        protected override void OnUpdate()
        {
            _highlight.Apply(Time.time);
        }

        public void SetSelectable(bool isSelectable) => _highlight.SetSelectable(isSelectable);

        // 実行リストのカードから指す場合は対象選択中ではないので、選べるかどうかに関係なく強調色にする
        public void SetFocused(bool isFocused) => _highlight.SetFocused(isFocused);

        public void OnPointerClick(PointerEventData eventData)
        {
            _clicked.OnNext(Unit.Default);
        }
    }
}
