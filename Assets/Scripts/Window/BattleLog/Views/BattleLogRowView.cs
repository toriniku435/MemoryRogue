using UnityEngine;
using UnityEngine.UI;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting;
using ToriStudio.MemoryRogue.Common.Views;

namespace ToriStudio.MemoryRogue.Window.BattleLog.Views
{
    /// <summary>
    /// バトルログの1行（BattleLogRowView.prefab）。行動中のログとログウインドウの両方で使う。
    /// 主語の顔、敵味方の色、結果の行の字下げを付けて見せるだけで、文は BattleLogLine で受け取る。
    /// </summary>
    public sealed class BattleLogRowView : ManagedComponentBase
    {
        [SerializeField] private RectTransform _content;
        [SerializeField] private Image _icon;
        [SerializeField] private CommonText _text;
        [SerializeField] private Image _sideBar;

        [SerializeField] private Color _playerColor = new Color(0f, 0.94f, 1f, 1f);
        [SerializeField] private Color _enemyColor = new Color(1f, 0.18f, 0.77f, 1f);
        [SerializeField] private Color _headerColor = new Color(1f, 0.9f, 0f, 1f);
        // 結果の行は行動の行より目立たないように
        [SerializeField][Range(0f, 1f)] private float _resultAlpha = 0.8f;
        [SerializeField][Range(0f, 1f)] private float _detailAlpha = 0.6f;
        [SerializeField] private float _indent = 32f;

        public RectTransform RectTransform => (RectTransform)transform;

        protected override void OnInitialize()
        {
        }

        public void Bind(BattleLogLine line)
        {
            var color = line.Side == BattleLogSide.Player ? _playerColor
                : line.Side == BattleLogSide.Enemy ? _enemyColor
                : _headerColor;

            _text.SetText(line.Text);
            float alpha = line.Indent >= 2 ? _detailAlpha : line.Indent == 1 ? _resultAlpha : 1f;
            _text.color = new Color(color.r, color.g, color.b, alpha);
            _text.alignment = line.Side == BattleLogSide.Neutral ? TMPro.TextAlignmentOptions.Center : TMPro.TextAlignmentOptions.Left;

            _icon.sprite = line.Icon;
            _icon.gameObject.SetActive(line.Icon != null);

            // 詳しい説明の行は帯を出さず、上の行にぶら下がって見えるようにする
            _sideBar.gameObject.SetActive(line.Side != BattleLogSide.Neutral && line.Indent < 2);
            _sideBar.color = color;

            _content.offsetMin = new Vector2(line.Indent * _indent, _content.offsetMin.y);
        }
    }
}
