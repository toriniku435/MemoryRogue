using R3;
using UnityEngine;
using UnityEngine.UI;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Foundation.Views;

namespace ToriStudio.MemoryRogue.Window.DeckEdit.Views
{
    /// <summary>
    /// デッキ編集の上に並ぶデッキの番号のタブ（01〜10）1つ分。選んでいるタブは明るく、アクティブなデッキには黄色の印。
    /// 押されたことを伝えるだけ。
    /// </summary>
    public sealed class DeckSlotTabView : ManagedComponentBase
    {
        [SerializeField] private CommonButton _button;
        [SerializeField] private Image _background;
        [SerializeField] private CommonText _numberText;
        [SerializeField] private GameObject _activeMark;

        // 地の画像は暗い板に枠なので色は枠に乗る。文字は暗い地の上なので明るい色にする
        [SerializeField] private Color _selectedColor = new Color(0.2f, 0.95f, 1f, 1f);
        [SerializeField] private Color _normalColor = new Color(0.2f, 0.95f, 1f, 0.3f);
        [SerializeField] private Color _selectedTextColor = new Color(0.91f, 0.98f, 1f, 1f);
        [SerializeField] private Color _normalTextColor = new Color(0.55f, 0.62f, 0.72f, 1f);
        [SerializeField] private Color _activeTextColor = new Color(1f, 0.9f, 0f, 1f);

        private int _index;

        private readonly Subject<int> _clicked = new Subject<int>();
        public Observable<int> Clicked => _clicked;

        protected override void OnInitialize()
        {
            _button.RegisterClick(HandleClicked);
        }

        // 表示は1始まり
        public void Show(int index, bool isSelected, bool isActive)
        {
            _index = index;
            _numberText.SetText((index + 1).ToString("00"));
            _background.color = isSelected ? _selectedColor : _normalColor;
            _numberText.color = isActive ? _activeTextColor : isSelected ? _selectedTextColor : _normalTextColor;
            if (_activeMark != null)
            {
                _activeMark.SetActive(isActive);
            }
        }

        private void HandleClicked()
        {
            _clicked.OnNext(_index);
        }
    }
}
