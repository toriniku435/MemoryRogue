using System.Collections.Generic;
using R3;
using UnityEngine;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Foundation.Views;

namespace ToriStudio.MemoryRogue.Features.Units
{
    /// <summary>
    /// 敵詳細のウインドウ（マップの EnemyDetailWindow.prefab、タイトルの EnemyCollectionWindow.prefab）。左に敵を並べ、選んだ敵の詳細を右に出す。
    /// 左の列とカードの一覧は、並べ直すたびに先頭へ戻す。どの敵を選ぶか・閉じるかは Presenter が決める。
    /// </summary>
    public sealed class EnemyDetailWindowView : ClosableWindowViewBase
    {
        [SerializeField] private CommonText _titleText;

        [Header("敵の一覧（左）")]
        [SerializeField] private Transform _slotParent;
        [SerializeField] private EnemyDetailSlotView _slotPrefab;
        // 並べる数が多いときだけ設定する
        [SerializeField] private UnityEngine.UI.ScrollRect _slotScroll;

        [Header("選んだ敵（右）")]
        [SerializeField] private CommonText _nameText;
        [SerializeField] private CommonText _statsText;
        [SerializeField] private CommonText _immunityText;
        [SerializeField] private CommonText _traitText;
        [SerializeField] private CommonText _cardsHeader;
        [SerializeField] private Transform _cardParent;
        [SerializeField] private EnemyCardRowView _cardRowPrefab;
        // _cardParent がその content
        [SerializeField] private UnityEngine.UI.ScrollRect _cardScroll;

        // 一度作った枠・行は破棄せず、アクティブ切り替えで使い回す
        private readonly List<EnemyDetailSlotView> _slots = new List<EnemyDetailSlotView>();
        private readonly List<EnemyCardRowView> _cardRows = new List<EnemyCardRowView>();

        private readonly Subject<int> _enemyClicked = new Subject<int>();
        public Observable<int> EnemyClicked => _enemyClicked;

        public void SetTexts(string title, string cardsHeader, string closeLabel)
        {
            _titleText.SetText(title);
            _cardsHeader.SetText(cardsHeader);
            SetCloseText(closeLabel);
        }

        public void SetEnemies(IReadOnlyList<EnemyDetailInfo> enemies)
        {
            for (int i = 0; i < enemies.Count; i++)
            {
                if (i >= _slots.Count)
                {
                    var slot = ManagedComponentInitializeHelper.Instantiate(_slotPrefab, _slotParent);
                    slot.Clicked.Subscribe(HandleSlotClicked);
                    _slots.Add(slot);
                }
                _slots[i].Bind(enemies[i]);
                _slots[i].SetActive(true);
            }
            for (int i = enemies.Count; i < _slots.Count; i++)
            {
                _slots[i].SetActive(false);
            }
            if (_slotScroll != null)
            {
                _slotScroll.verticalNormalizedPosition = 1f;
            }
        }

        public void ShowSelected(int index, EnemyDetailInfo info)
        {
            for (int i = 0; i < _slots.Count; i++)
            {
                _slots[i].SetSelected(i == index);
            }

            _nameText.SetText(info.Count > 1 ? $"{info.Name}  x{info.Count}" : info.Name);
            _statsText.SetText(info.Stats);
            _immunityText.gameObject.SetActive(!string.IsNullOrEmpty(info.Immunities));
            _immunityText.SetText(info.Immunities);
            _traitText.SetText(info.Trait);

            for (int i = 0; i < info.Cards.Count; i++)
            {
                if (i >= _cardRows.Count)
                {
                    var row = ManagedComponentInitializeHelper.Instantiate(_cardRowPrefab, _cardParent);
                    _cardRows.Add(row);
                }
                _cardRows[i].Bind(info.Cards[i]);
                _cardRows[i].SetActive(true);
            }
            for (int i = info.Cards.Count; i < _cardRows.Count; i++)
            {
                _cardRows[i].SetActive(false);
            }
            ScrollCardsToTop();
        }

        // 行の数が変わった直後は content の高さがまだ古いので、組み直してから先頭へ戻す
        private void ScrollCardsToTop()
        {
            if (_cardScroll == null) return;
            _cardScroll.StopMovement();
            UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(_cardScroll.content);
            _cardScroll.verticalNormalizedPosition = 1f;
        }

        private void HandleSlotClicked(EnemyDetailSlotView slot)
        {
            if (!IsOpen) return;
            _enemyClicked.OnNext(_slots.IndexOf(slot));
        }
    }
}
