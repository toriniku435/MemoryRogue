using R3;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.BattleScene.Shared
{
    /// <summary>
    /// プレイヤーが今「指している」ユニット。戦場のユニットを強調するためだけの状態。
    /// Units（対象の候補一覧）と Piles（実行リストのカード）の Presenter が書き、各ユニットの Presenter が読む。持つのは Scope の BattleModuleFactory。
    /// </summary>
    public sealed class TargetFocusModel
    {
        private readonly ReactiveProperty<UnitStatusModel> _focusedTarget = new ReactiveProperty<UnitStatusModel>();
        public ReadOnlyReactiveProperty<UnitStatusModel> FocusedTarget => _focusedTarget;

        public void Focus(UnitStatusModel target)
        {
            _focusedTarget.Value = target;
        }

        // 隣へ移ると新しい方の Enter の後に古い方の Exit が来ることがあるので、指していたのがそのユニットのときだけ外す
        public void Unfocus(UnitStatusModel target)
        {
            if (_focusedTarget.Value != target) return;
            Focus(null);
        }

        public void Clear()
        {
            Focus(null);
        }
    }
}
