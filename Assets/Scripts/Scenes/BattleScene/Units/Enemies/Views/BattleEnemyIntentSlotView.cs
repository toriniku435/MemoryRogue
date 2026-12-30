using R3;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Foundation.Views;

namespace ToriStudio.MemoryRogue.BattleScene.Units
{
    /// <summary>
    /// 敵の予告スロット1つの表示と、カーソルの出入り・タップを流すこと。何を出すかは Presenter が決める。
    /// </summary>
    public sealed class BattleEnemyIntentSlotView : ManagedComponentBase, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        [SerializeField] private CommonText _nameText;
        [SerializeField] private Image _illustration;
        [SerializeField] private GameObject _skippedOverlay;

        private readonly Subject<Unit> _hovered = new Subject<Unit>();
        public Observable<Unit> Hovered => _hovered;

        private readonly Subject<Unit> _unhovered = new Subject<Unit>();
        public Observable<Unit> Unhovered => _unhovered;

        private readonly Subject<Unit> _clicked = new Subject<Unit>();
        public Observable<Unit> Clicked => _clicked;

        protected override void OnInitialize()
        {
        }

        public void Set(string cardName, Sprite illustration, bool willAct)
        {
            if (_nameText != null)
            {
                _nameText.SetText(cardName);
            }
            if (_illustration != null)
            {
                _illustration.sprite = illustration;
                _illustration.enabled = illustration != null;
            }
            if (_skippedOverlay != null)
            {
                _skippedOverlay.SetActive(!willAct);
            }
        }

        public void OnPointerEnter(PointerEventData eventData) => _hovered.OnNext(Unit.Default);

        public void OnPointerExit(PointerEventData eventData) => _unhovered.OnNext(Unit.Default);

        public void OnPointerClick(PointerEventData eventData) => _clicked.OnNext(Unit.Default);

        // 隠れると OnPointerExit が来ないので、詳細パネルが出たまま残らないようここで取り消す
        private void OnDisable() => _unhovered.OnNext(Unit.Default);
    }
}
