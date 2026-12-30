using UnityEngine;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Features.Palette;
using ToriStudio.MemoryRogue.Foundation.Views;

namespace ToriStudio.MemoryRogue.Window.DeckEdit.Views
{
    /// <summary>
    /// デッキの枚数表示（上限までのゲージと「12/20」）。保存できない理由が押す前から分かるよう、ちょうど上限でないうちは
    /// 数字を警告色にする。超えているときもゲージは満杯のままで、超えた分は数字で見せる。
    /// </summary>
    public sealed class DeckEditCountView : ManagedComponentBase
    {
        [SerializeField] private CommonText _countText;
        [SerializeField] private SegmentGaugeView _gauge;
        [SerializeField] private GamePalette _palette;
        [SerializeField] private Color _completeColor = new Color(0.49f, 1f, 0.31f, 1f);

        protected override void OnInitialize()
        {
        }

        public void SetCount(int count, int max)
        {
            _countText.SetText($"{count}/{max}");
            _countText.color = count == max ? _completeColor : _palette.Unmet;
            if (_gauge != null)
            {
                _gauge.SetValue(count, max);
            }
        }
    }
}
