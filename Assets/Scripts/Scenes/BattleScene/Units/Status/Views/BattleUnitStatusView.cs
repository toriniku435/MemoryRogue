using System.Collections.Generic;
using R3;
using UnityEngine;
using UnityEngine.UI;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.Foundation.Views;

namespace ToriStudio.MemoryRogue.BattleScene.Units
{
    /// <summary>
    /// ユニット1体の表示（HP・メモリー・名前・立ち絵と動く見た目・状態効果・ブロック）と、対象としてのクリックを流すこと。
    /// 何を出すかは UnitPresenter が決める。未設定の部品はそのユニットでは出さない（敵のメモリーなど）。
    /// </summary>
    public sealed class BattleUnitStatusView : ManagedComponentBase
    {
        [SerializeField] private CommonText _hpText;
        [SerializeField] private CommonText _staminaText;
        [SerializeField] private BattleUnitTargetView _targetView;
        [SerializeField] private GameObject _staminaParent;
        [SerializeField] private SegmentGaugeView _staminaGauge;
        [SerializeField] private Transform _statusEffectParent;
        [SerializeField] private StatusEffectView _statusEffectViewPrefab;
        [SerializeField] private CommonText _statusHeader;
        [SerializeField] private Image _portraitImage;
        [SerializeField] private CommonText _nameText;
        // 右端のアンカーを残りHPの割合に合わせて縮める（Filled と違い、角丸の 9-slice が潰れない）
        [SerializeField] private RectTransform _hpFill;
        [SerializeField] private BattleUnitEffectView _effectView;
        [SerializeField] private BattleBlockBarrierView _blockBarrier;
        [SerializeField] private BattleEnemyIntentView _intentView;
        [SerializeField] private BattlePriorityTargetView _priorityTargetView;
        [SerializeField] private Color _priorityNameColor = new Color(1f, 0.902f, 0f, 1f);
        [SerializeField] private Color _defeatedPortraitColor = new Color(0.6f, 0.55f, 0.65f, 0.45f);

        private readonly List<StatusEffectView> _statusEffectViews = new List<StatusEffectView>();
        private Color? _normalNameColor;
        // ApplyVisual で作るまでは null で、立ち絵の1枚絵が出ている
        private IUnitVisual _visual;
        // false ならタップを StatusEffectClicked で伝え、開くのは SetExpandedStatusEffect（タッチ用）
        private bool _statusExpandsOnHover = true;
        private int _expandedStatusIndex = -1;

        // 引数は上からの番号
        private readonly Subject<int> _statusEffectClicked = new Subject<int>();
        public Observable<int> StatusEffectClicked => _statusEffectClicked;

        public Observable<Unit> TargetClicked => _targetView.Clicked;

        public BattleEnemyIntentView IntentView => _intentView;

        public Sprite PortraitSprite => _portraitImage != null ? _portraitImage.sprite : null;

        protected override void OnInitialize()
        {
        }

        public void SetTargetSelectable(bool isSelectable)
        {
            _targetView.SetSelectable(isSelectable);
        }

        public void SetTargetFocused(bool isFocused)
        {
            _targetView.SetFocused(isFocused);
        }

        public void SetPriorityTarget(bool isPriority)
        {
            if (_priorityTargetView != null)
            {
                _priorityTargetView.SetVisible(isPriority);
            }

            if (_nameText == null) return;
            if (_normalNameColor == null)
            {
                _normalNameColor = _nameText.color;
            }
            _nameText.color = isPriority ? _priorityNameColor : _normalNameColor.Value;
        }

        public void SetStaminaActive(bool isActive)
        {
            _staminaParent.SetActive(isActive);
        }

        public void SetHp(int currentHp, int maxHp)
        {
            _hpText.SetText($"{currentHp}/{maxHp}");

            if (_hpFill == null) return;
            float ratio = maxHp > 0 ? Mathf.Clamp01((float)currentHp / maxHp) : 0f;
            _hpFill.anchorMax = new Vector2(ratio, _hpFill.anchorMax.y);
            _hpFill.gameObject.SetActive(ratio > 0f);
        }

        // null か空なら名前の欄ごと隠す
        public void SetName(string unitName)
        {
            if (_nameText == null) return;
            bool hasName = !string.IsNullOrEmpty(unitName);
            _nameText.gameObject.SetActive(hasName);
            if (hasName)
            {
                _nameText.SetText(unitName);
            }
        }

        // null のときはシーンに置いてある絵をそのまま使う
        public void SetPortrait(Sprite portrait)
        {
            if (_portraitImage == null || portrait == null) return;
            _portraitImage.sprite = portrait;
        }

        // 定義が無ければ何もせず null（1枚絵のまま）
        public IUnitVisual ApplyVisual(UnitVisualDefinition definition)
        {
            if (definition == null || _portraitImage == null || _visual != null) return _visual;

            if (definition.Icon != null)
            {
                _portraitImage.sprite = definition.Icon;
            }
            _visual = definition.Create(_portraitImage.rectTransform);
            // 1枚絵は描かないが、スプライトは候補一覧などのアイコンとして読まれるので残す
            _portraitImage.enabled = false;
            if (_effectView != null)
            {
                _effectView.SetColorTarget(_visual);
            }
            return _visual;
        }

        public void PlayAction()
        {
            _visual?.PlayAction();
        }

        public void SetBlock(int value, bool animate)
        {
            if (_blockBarrier != null)
            {
                _blockBarrier.SetValue(value, animate);
            }
        }

        public void PlayStatusText(string text, bool isBlocked)
        {
            if (_effectView != null)
            {
                _effectView.PlayStatusText(text, isBlocked);
            }
        }

        public void PlayHpChanged(int delta, string cause)
        {
            if (_effectView != null)
            {
                _effectView.PlayHpChanged(delta, cause);
            }
            if (delta < 0)
            {
                _visual?.PlayHit();
            }
        }

        public void SetDefeated(bool isDefeated)
        {
            var color = isDefeated ? _defeatedPortraitColor : Color.white;
            _visual?.SetDefeated(isDefeated);
            if (_effectView != null)
            {
                _effectView.SetBaseColor(color);
            }
            else if (_visual != null)
            {
                _visual.SetColor(color);
            }
            else if (_portraitImage != null)
            {
                _portraitImage.color = color;
            }
        }

        public void SetStamina(int stamina, int maxStamina)
        {
            if (_staminaText == null || !_staminaParent.activeSelf) return;
            _staminaText.SetText($"{stamina}/{maxStamina}");
            if (_staminaGauge != null)
            {
                _staminaGauge.SetValue(stamina, maxStamina);
            }
        }

        public void SetStatusHeader(string text)
        {
            if (_statusHeader != null)
            {
                _statusHeader.SetText(text);
            }
        }

        // 作った View は破棄せず、アクティブを切り替えて使い回す
        public void SetStatusEffects(IReadOnlyList<StatusEffectDisplayData> statusEffects)
        {
            if (_statusEffectParent == null || _statusEffectViewPrefab == null) return;
            if (_statusHeader != null)
            {
                _statusHeader.gameObject.SetActive(statusEffects.Count > 0);
            }

            for (int i = 0; i < statusEffects.Count; i++)
            {
                if (i >= _statusEffectViews.Count)
                {
                    var created = ManagedComponentInitializeHelper.Instantiate(
                        _statusEffectViewPrefab,
                        _statusEffectParent);
                    int index = i;
                    created.Clicked.Subscribe(_ => _statusEffectClicked.OnNext(index));
                    created.ExpandsOnHover = _statusExpandsOnHover;
                    _statusEffectViews.Add(created);
                }

                _statusEffectViews[i].SetStatusEffect(statusEffects[i].Name, statusEffects[i].Description);
                _statusEffectViews[i].SetActive(true);
            }

            for (int i = statusEffects.Count; i < _statusEffectViews.Count; i++)
            {
                _statusEffectViews[i].SetActive(false);
            }
            if (!_statusExpandsOnHover)
            {
                ApplyExpandedStatusEffect();
            }
        }

        public void SetStatusEffectsExpandOnHover(bool expandsOnHover)
        {
            _statusExpandsOnHover = expandsOnHover;
            foreach (var view in _statusEffectViews)
            {
                view.ExpandsOnHover = expandsOnHover;
            }
        }

        // -1 で全部閉じる。一覧が付け直されても開いたままにする
        public void SetExpandedStatusEffect(int index)
        {
            _expandedStatusIndex = index;
            ApplyExpandedStatusEffect();
        }

        private void ApplyExpandedStatusEffect()
        {
            for (int i = 0; i < _statusEffectViews.Count; i++)
            {
                if (_statusEffectViews[i].gameObject.activeSelf)
                {
                    _statusEffectViews[i].SetExpanded(i == _expandedStatusIndex);
                }
            }
        }
    }
}
