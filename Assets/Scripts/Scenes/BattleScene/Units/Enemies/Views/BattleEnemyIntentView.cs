using System.Collections.Generic;
using R3;
using UnityEngine;
using ToriStudio.Framework2D.VContainer;

namespace ToriStudio.MemoryRogue.BattleScene.Units
{
    /// <summary>
    /// 敵の次の行動の予告（スロットの列）の表示。スロットは並べて置いておき、使う数だけ出す。
    /// 何を出すかは EnemyIntentPresenter が決める。
    /// </summary>
    public sealed class BattleEnemyIntentView : ManagedComponentBase
    {
        [SerializeField] private BattleEnemyIntentSlotView[] _slots;
        [SerializeField] private ToriStudio.MemoryRogue.Foundation.Views.CommonText _header;

        public int SlotCount => _slots.Length;

        // 引数はスロットの番号
        private readonly Subject<int> _slotHovered = new Subject<int>();
        public Observable<int> SlotHovered => _slotHovered;

        private readonly Subject<int> _slotUnhovered = new Subject<int>();
        public Observable<int> SlotUnhovered => _slotUnhovered;

        private readonly Subject<int> _slotClicked = new Subject<int>();
        public Observable<int> SlotClicked => _slotClicked;

        protected override void OnInitialize()
        {
            for (int i = 0; i < _slots.Length; i++)
            {
                int index = i;
                _slots[i].Hovered.Subscribe(_ => _slotHovered.OnNext(index));
                _slots[i].Unhovered.Subscribe(_ => _slotUnhovered.OnNext(index));
                _slots[i].Clicked.Subscribe(_ => _slotClicked.OnNext(index));
            }
        }

        public void SetHeader(string text)
        {
            if (_header != null)
            {
                _header.SetText(text);
            }
        }

        public void SetVisible(bool visible)
        {
            gameObject.SetActive(visible);
        }

        // スロットより多い分は出さない
        public void SetActions(IReadOnlyList<(string Name, Sprite Illustration, bool WillAct)> actions)
        {
            for (int i = 0; i < _slots.Length; i++)
            {
                bool used = i < actions.Count;
                _slots[i].gameObject.SetActive(used);
                if (used)
                {
                    _slots[i].Set(actions[i].Name, actions[i].Illustration, actions[i].WillAct);
                }
            }
        }
    }
}
