using R3;

namespace ToriStudio.MemoryRogue.BattleScene.Piles
{
    /// <summary>
    /// プレイヤーが手札からカードを積める間かどうか。開け閉めは司令塔（Scope の BattleFlow）が窓口を通して命じる。
    /// 手札の操作・暗くするか・実行ボタン・空の手札の案内はこれを読み、ターンの段階は見ない。
    /// </summary>
    public sealed class PlayerInputModel
    {
        private readonly ReactiveProperty<bool> _isOpen = new ReactiveProperty<bool>(false);
        public ReadOnlyReactiveProperty<bool> IsOpen => _isOpen;

        public void Open()
        {
            _isOpen.Value = true;
        }

        public void Close()
        {
            _isOpen.Value = false;
        }
    }
}
