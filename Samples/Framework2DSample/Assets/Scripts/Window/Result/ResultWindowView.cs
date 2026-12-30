using UnityEngine;
using UnityEngine.UI;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.ScreenSheets;

namespace Framework2DSample
{
    /// <summary>
    /// 結果のウインドウの表示。開くときに ScreenSheet を有効にすると一番上に重なり、後ろのぼかしと入力止めはシートの設定で効く
    /// </summary>
    public sealed class ResultWindowView : ManagedComponentBase
    {
        [SerializeField] private ScreenSheet _sheet;
        [SerializeField] private GameObject _dialog;
        [SerializeField] private Text _scoreText;
        [SerializeField] private GameObject _bestMark;
        [SerializeField] private ButtonView _backButton;

        public ButtonView BackButton => _backButton;

        public bool IsOpen => _dialog.activeSelf;

        protected override void OnInitialize()
        {
        }

        public void Show(int score, bool isBest)
        {
            _scoreText.text = score.ToString();
            _bestMark.SetActive(isBest);
            _dialog.SetActive(true);
            _sheet.Activate();
        }

        public void Hide()
        {
            _sheet.Deactivate();
            _dialog.SetActive(false);
        }
    }
}
