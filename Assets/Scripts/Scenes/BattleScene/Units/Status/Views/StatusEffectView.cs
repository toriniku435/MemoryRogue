using R3;
using UnityEngine;
using UnityEngine.EventSystems;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Foundation.Views;

namespace ToriStudio.MemoryRogue.BattleScene.Units
{
    /// <summary>
    /// 状態効果1件の見出しと、指している間だけ開く説明の吹き出し（常に出すと一覧が縦に伸びすぎる）。
    /// タッチでは ExpandsOnHover を切り、タップ（Clicked）を受けた側が SetExpanded で開け閉めする。
    /// </summary>
    public sealed class StatusEffectView : ManagedComponentBase, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        // 同じ Canvas の手札などより手前に出す
        private const int TooltipSortingOrder = 50;

        [SerializeField] private CommonText _nameText;
        [SerializeField] private CommonText _descriptionText;
        // 未設定なら説明の文字だけを出し入れする
        [SerializeField] private GameObject _tooltip;

        public bool ExpandsOnHover { get; set; } = true;

        private readonly Subject<Unit> _clicked = new Subject<Unit>();
        public Observable<Unit> Clicked => _clicked;

        protected override void OnInitialize() => SetExpanded(false);

        public void SetStatusEffect(string name, string description)
        {
            _nameText.SetText(name);
            _descriptionText.SetText(description);
        }

        public void SetActive(bool isActive)
        {
            gameObject.SetActive(isActive);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (ExpandsOnHover)
            {
                SetExpanded(true);
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (ExpandsOnHover)
            {
                SetExpanded(false);
            }
        }

        public void OnPointerClick(PointerEventData eventData) => _clicked.OnNext(Unit.Default);

        public void SetExpanded(bool isExpanded)
        {
            var target = _tooltip != null ? _tooltip : (_descriptionText != null ? _descriptionText.gameObject : null);
            if (target == null) return;
            target.SetActive(isExpanded);

            // 入れ子の Canvas は有効になった時点で描画順の上書きが外れることがあるので、出すたびに掛け直す
            if (isExpanded && target.TryGetComponent<Canvas>(out var canvas))
            {
                canvas.overrideSorting = true;
                canvas.sortingOrder = TooltipSortingOrder;
            }
        }

        // 隠れて使い回されるときは閉じた状態に戻す
        private void OnDisable() => SetExpanded(false);
    }
}
