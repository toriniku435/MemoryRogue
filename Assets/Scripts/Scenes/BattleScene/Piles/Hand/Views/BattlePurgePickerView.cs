using System;
using R3;
using UnityEngine;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Foundation.Views;
using ToriStudio.MemoryRogue.Foundation.VisualMotion;

namespace ToriStudio.MemoryRogue.BattleScene.Piles
{
    /// <summary>
    /// パージする手札を選んでいる間、そのカードの上に出すパネル（// SELECT PURGE、選んだ数、決定ボタン）。
    /// 手札を選ぶのは手札の側。位置は毎フレーム目印のカードから取り直す。
    /// </summary>
    public sealed class BattlePurgePickerView : ManagedComponentBase
    {
        // ピボットは下中央（カードの上端から上へ伸びる）
        [SerializeField] private RectTransform _panel;
        [SerializeField] private CommonText _hintText;
        [SerializeField] private CommonText _countText;
        [SerializeField] private CommonButton _confirmButton;
        [SerializeField] private CommonText _confirmLabel;
        [SerializeField] private float _offsetY = 12f;
        [SerializeField] private LineOpenMotion _openMotion = new LineOpenMotion(0.12f, 0.1f);

        private Func<RectTransform> _anchorProvider;

        private readonly Subject<Unit> _confirmClicked = new Subject<Unit>();
        public Observable<Unit> ConfirmClicked => _confirmClicked;

        protected override void OnInitialize()
        {
            _confirmButton.RegisterClick(HandleConfirm);
            _openMotion.Bind(_panel);
        }

        protected override void OnLateUpdate()
        {
            _openMotion.Tick(MotionTimeHelper.Cap(Time.unscaledDeltaTime));
            Follow();
        }

        public void Show(Func<RectTransform> anchorProvider)
        {
            _anchorProvider = anchorProvider;
            gameObject.SetActive(true);
            _openMotion.Open();
            Follow();
        }

        public void Hide()
        {
            _anchorProvider = null;
            gameObject.SetActive(false);
        }

        public void SetTexts(string hint, string confirm)
        {
            _hintText.SetText(hint);
            _confirmLabel.SetText(confirm);
        }

        public void SetCount(int chosen, int capacity)
        {
            _countText.SetText($"{chosen}/{capacity}");
            _confirmButton.interactable = chosen > 0;
        }

        private void HandleConfirm()
        {
            _confirmClicked.OnNext(Unit.Default);
        }

        private void Follow()
        {
            var anchor = _anchorProvider?.Invoke();
            if (anchor == null) return;

            var top = anchor.TransformPoint(new Vector3(0f, anchor.rect.yMax, 0f));
            _panel.position = top;
            _panel.anchoredPosition += Vector2.up * _offsetY;
        }
    }
}
