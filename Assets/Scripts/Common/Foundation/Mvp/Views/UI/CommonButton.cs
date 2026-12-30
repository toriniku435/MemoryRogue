using System;
using R3;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using VContainer;
using ToriStudio.SoundPlayback;
using ToriStudio.MemoryRogue.Common.PackageImpl.SoundPlayback;

namespace ToriStudio.MemoryRogue.Common.Views
{
    /// <summary>
    /// プロジェクト共通のボタン。全ボタンに共通の振る舞い（今は操作音）はここに足す。
    /// 役割のあるボタンは Inspector で _clickSe を変える（Confirm / Cancel など）。
    /// </summary>
    public class CommonButton : Button
    {
        [SerializeField] private SeId _clickSe = SeId.Click;
        [SerializeField] private SeId _hoverSe = SeId.Hover;

        // Button を継ぐので ManagedComponentBase には乗れず、同じく注入で受け取る
        private ISePlayer _sePlayer = NullSePlayer.Instance;

        // onClick は呼ばれない。押せない理由を伝えたいときに使う
        private readonly Subject<Unit> _disabledClicked = new Subject<Unit>();
        public Observable<Unit> DisabledClicked => _disabledClicked;

        protected override void OnDestroy()
        {
            onClick.RemoveAllListeners();
            base.OnDestroy();
        }

        // 解除はボタンの OnDestroy がまとめて行うので、呼び出し側は解除しない。ボタンより先に役目を終えるものは使わない
        public void RegisterClick(Action onClick)
        {
            this.onClick.AddListener(onClick.Invoke);
        }

        [Inject]
        public void InjectSePlayer(ISePlayer sePlayer)
        {
            _sePlayer = sePlayer ?? NullSePlayer.Instance;
        }

        public override void OnPointerEnter(PointerEventData eventData)
        {
            base.OnPointerEnter(eventData);
            if (IsInteractable())
            {
                _sePlayer.PlaySe(_hoverSe);
            }
        }

        public override void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
            {
                _sePlayer.PlaySe(IsInteractable() ? _clickSe : SeId.Error);
                if (!IsInteractable())
                {
                    _disabledClicked.OnNext(Unit.Default);
                }
            }
            base.OnPointerClick(eventData);
        }
    }
}
