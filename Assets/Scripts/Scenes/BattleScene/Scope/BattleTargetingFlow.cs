using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.BattleScene.Piles;
using ToriStudio.MemoryRogue.BattleScene.Shared;
using ToriStudio.MemoryRogue.BattleScene.Units;

namespace ToriStudio.MemoryRogue.BattleScene.Scope
{
    /// <summary>
    /// 手札で選んだカードを、どの相手へ向けて積むかの司令塔: Piles の知らせを受けて Units に向け先を聞き、決まったら Piles に積ませる。
    /// 対象待ちの状態（Shared の TargetChoiceModel）を書くのはここだけ。使えるかは Piles、選べる相手かは Units が決める。
    /// </summary>
    public sealed class BattleTargetingFlow
    {
        private readonly TargetChoiceModel _choice;
        private readonly BattleUnitsFacade _units;
        private readonly BattleCardPilesFacade _piles;

        public BattleTargetingFlow(TargetChoiceModel choice, BattleUnitsFacade units, BattleCardPilesFacade piles)
        {
            _choice = choice;
            _units = units;
            _piles = piles;
        }

        // 積めなくなる（実行が始まる・打ち切られる）ときに BattleFlow が呼ぶ。対象待ちのまま残さない
        public void CloseChoice() => _choice.Clear();

        // BattleModuleConnector が Connect のときに呼ぶ。Piles から聞くことと、Piles に答えることをここで決める
        public BattleCardPilesTargetingAccess CreatePilesAccess()
        {
            return new BattleCardPilesTargetingAccess(
                pendingCard: _choice.PendingCard,
                needsTargetChoice: NeedsTargetChoice,
                onPlayRequested: OnPlayRequested,
                onTargetChoiceRequested: _choice.Begin,
                onTargetChoiceCancelled: _choice.Clear);
        }

        // 選べるかは Units が決め、選べた相手で積むかはここが決める
        public BattleUnitsConnections CreateUnitsConnections()
        {
            return new BattleUnitsConnections(
                pendingCard: _choice.PendingCard,
                pendingCardAnchor: () => _piles.PendingCardTransform,
                onTargetChosen: OnTargetChosen,
                onTargetPickerPointerOverChanged: _piles.OnTargetPickerPointerChanged);
        }

        private bool NeedsTargetChoice(CardData card) => _units.ChooseTarget(card, usePriority: false) == null;

        // クリックで使うときは、選ぶ余地があっても優先ターゲットに向ける（別の敵にしたいときは候補一覧で選ぶ）
        private void OnPlayRequested(CardData card, int handIndex)
        {
            var target = _units.ChooseTarget(card, usePriority: true);
            if (target == null) return;

            _piles.Queue(card, handIndex, target);
        }

        // 対象待ちを先に解く: Piles は「解ける → 手札から抜ける」の順で、抜ける1枚を見分ける
        private void OnTargetChosen(UnitStatusModel target)
        {
            if (!_choice.IsChoosing) return;

            var card = _choice.PendingCard.CurrentValue;
            int handIndex = _choice.HandIndex;
            _choice.Clear();
            _piles.Queue(card, handIndex, target);
        }
    }
}
