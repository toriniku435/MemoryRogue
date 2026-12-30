using R3;
using UnityEngine;
using UnityEngine.UI;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Foundation.Views;
using ToriStudio.MemoryRogue.Foundation.VisualMotion;

namespace ToriStudio.MemoryRogue.Features.Units
{
    /// <summary>
    /// 敵詳細ウインドウの左の列の1枠（動く立ち絵と名前）。選ばれている間はカーソルが指し、まだ出会っていない敵は黒い影に「？」を重ねる。
    /// クリックを伝えるだけで、選ぶのは Presenter。
    /// </summary>
    public sealed class EnemyDetailSlotView : ManagedComponentBase
    {
        [SerializeField] private CommonButton _button;
        // 敵は戦闘と同じく左向きにするので、x スケール -1 にしてある
        [SerializeField] private RectTransform _visualRoot;
        [SerializeField] private Image _iconImage;
        [SerializeField] private CommonText _nameText;
        [SerializeField] private CommonText _countText;
        // ドット絵に合わせて 2 画素の段で揺らす
        [SerializeField] private SwingMotion _cursor = new SwingMotion(
            Vector2.right,
            new SwingSettings(0f, 6f, 6f, 2f));
        [SerializeField] private GameObject _selectedFrame;
        [SerializeField] private GameObject _unknownMark;

        private UnitVisualDefinition _visualDefinition;
        private GameObject _visualObject;
        private IUnitVisual _visual;
        private bool _isSelected;

        private readonly Subject<EnemyDetailSlotView> _clicked = new Subject<EnemyDetailSlotView>();
        public Observable<EnemyDetailSlotView> Clicked => _clicked;

        // 閉じたウインドウの中で作られ、選択状態が付いたあとで初期化が走ることがあるので、
        // ここでは選択状態に触らない（外すと、開いた瞬間にカーソルが消える）
        protected override void OnInitialize()
        {
            _button.RegisterClick(HandleClicked);
        }

        protected override void OnUpdate()
        {
            if (!_isSelected) return;
            _cursor.Apply(Time.unscaledTime);
        }

        public void Bind(EnemyDetailInfo info)
        {
            _nameText.SetText(info.Name);
            _countText.gameObject.SetActive(info.Count > 1);
            _countText.SetText($"x{info.Count}");
            BindVisual(info);

            // 同じ見た目を使い回すので、毎回色を付け直す
            var color = info.IsDiscovered ? Color.white : Color.black;
            _visual?.SetColor(color);
            _iconImage.color = color;
            if (_unknownMark != null)
            {
                _unknownMark.SetActive(!info.IsDiscovered);
            }
        }

        public void SetActive(bool isActive)
        {
            gameObject.SetActive(isActive);
        }

        public void SetSelected(bool isSelected)
        {
            _isSelected = isSelected;
            _cursor.SetVisible(isSelected);
            _selectedFrame.SetActive(isSelected);
        }

        private void HandleClicked()
        {
            _clicked.OnNext(this);
        }

        // 同じ敵のまま出し直すときは作り直さない（アイドルが頭から始まってしまうので）
        private void BindVisual(EnemyDetailInfo info)
        {
            if (_visualObject != null && _visualDefinition == info.Visual) return;

            if (_visualObject != null)
            {
                Destroy(_visualObject);
            }
            _visualObject = null;
            _visual = null;
            _visualDefinition = info.Visual;

            if (info.Visual != null)
            {
                _visual = info.Visual.Create(_visualRoot);
                _visualObject = (_visual as Component)?.gameObject;
            }

            _iconImage.sprite = info.Icon;
            _iconImage.enabled = _visualObject == null && info.Icon != null;
        }
    }
}
