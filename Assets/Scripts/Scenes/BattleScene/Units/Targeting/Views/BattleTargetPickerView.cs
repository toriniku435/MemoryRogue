using System;
using System.Collections.Generic;
using R3;
using UnityEngine;
using UnityEngine.EventSystems;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Foundation.VisualMotion;

namespace ToriStudio.MemoryRogue.BattleScene.Units
{
    /// <summary>
    /// 対象選択中に、選んだカードのすぐ上に出す対象の候補一覧の表示と並べ方。何を並べるかは Presenter が決める。
    /// カードが動いても付いていくよう、位置は毎フレーム目印のカードから取り直す。
    /// </summary>
    public sealed class BattleTargetPickerView : ManagedComponentBase, IPointerEnterHandler, IPointerExitHandler
    {
        // ピボットは下中央（カードの上端から上へ伸びる）
        [SerializeField] private RectTransform _panel;
        [SerializeField] private RectTransform _optionParent;
        [SerializeField] private BattleTargetOptionView _optionPrefab;
        [SerializeField] private float _optionWidth = 104f;
        [SerializeField] private float _optionSpacing = 12f;
        [SerializeField] private float _padding = 16f;
        // 候補が1件のときでも見出しがはみ出さないように
        [SerializeField] private float _minPanelWidth = 250f;
        [SerializeField] private float _offsetY = 12f;
        [SerializeField] private LineOpenMotion _openMotion = new LineOpenMotion(0.12f, 0.1f);

        private readonly List<BattleTargetOptionView> _options = new List<BattleTargetOptionView>();
        private Func<RectTransform> _anchorProvider;
        private RectTransform _anchor;

        // カードから候補へ移る間に選択を外さないために使う
        private readonly Subject<bool> _pointerOverChanged = new Subject<bool>();
        public Observable<bool> PointerOverChanged => _pointerOverChanged;

        protected override void OnInitialize()
        {
            _openMotion.Bind(_panel);
        }

        // 手札のカードが動いた後に合わせたいので LateUpdate で追う
        protected override void OnLateUpdate()
        {
            _openMotion.Tick(Time.unscaledDeltaTime);
            var anchor = _anchorProvider?.Invoke();
            if (anchor != null && anchor != _anchor)
            {
                _anchor = anchor;
                _openMotion.Open();
            }
            Follow();
        }

        public void OnPointerEnter(PointerEventData eventData) => _pointerOverChanged.OnNext(true);

        public void OnPointerExit(PointerEventData eventData) => _pointerOverChanged.OnNext(false);

        public void SetOptionCount(int count)
        {
            for (int i = _options.Count; i < count; i++)
            {
                var option = ManagedComponentInitializeHelper.Instantiate(_optionPrefab, _optionParent);
                _options.Add(option);
            }

            float total = count * _optionWidth + Mathf.Max(0, count - 1) * _optionSpacing;
            for (int i = 0; i < _options.Count; i++)
            {
                bool active = i < count;
                _options[i].SetActive(active);
                if (active)
                {
                    _options[i].RectTransform.anchoredPosition = new Vector2(
                        -total / 2f + _optionWidth / 2f + i * (_optionWidth + _optionSpacing),
                        0f);
                }
            }

            _panel.sizeDelta = new Vector2(Mathf.Max(total + _padding * 2f, _minPanelWidth), _panel.sizeDelta.y);
        }

        public BattleTargetOptionView GetOption(int index)
        {
            return _options[index];
        }

        // 目印が別のカードに変わったら、そちらへ移って開き直す
        public void Show(Func<RectTransform> anchorProvider)
        {
            _anchorProvider = anchorProvider;
            _anchor = anchorProvider?.Invoke();
            gameObject.SetActive(true);
            _openMotion.Open();
            Follow();
        }

        public void Hide()
        {
            _anchorProvider = null;
            _anchor = null;
            gameObject.SetActive(false);
        }

        private void OnDisable() => _pointerOverChanged.OnNext(false);

        private void Follow()
        {
            if (_anchor == null) return;

            var top = _anchor.TransformPoint(new Vector3(0f, _anchor.rect.yMax, 0f));
            _panel.position = top;
            _panel.anchoredPosition += Vector2.up * _offsetY;
        }
    }
}
