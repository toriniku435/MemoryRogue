using ToriStudio.MemoryRogue.Features.Battle;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.BattleScene.Shared;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// テスト用に、手札で選んだカードを積むまでを、手札の Presenter（使えるかの確認）と司令塔 BattleTargetingFlow と同じ手順で行う。
    /// 司令塔は窓口どうしをつなぐので組み立てられず、ここに手順を写してある。BattleTargetingFlow を変えたらここも揃えること。
    /// </summary>
    public sealed class BattleTargetingDriver
    {
        private readonly BattleCardQueueUseCase _queue;
        private readonly BattleTargetResolver _resolver;

        public TargetChoiceModel Choice { get; } = new TargetChoiceModel();

        public BattleTargetingDriver(BattleCardQueueUseCase queue, BattleTargetResolver resolver)
        {
            _queue = queue;
            _resolver = resolver;
        }

        // 手札でカーソルを止めた（タップした）ときの、対象を選ばせる流れ
        public bool TrySelectCard(CardData card, int handIndex = -1)
        {
            if (!_queue.CanSelectCard(card)) return false;

            Choice.Begin(card, handIndex);
            return true;
        }

        // 候補一覧やユニットで選べた相手（選べるかは Units が確かめた後）
        public bool SelectTarget(UnitStatusModel target)
        {
            if (!Choice.IsChoosing) return false;

            var card = Choice.PendingCard.CurrentValue;
            int handIndex = Choice.HandIndex;
            Choice.Clear();
            return _queue.Queue(card, handIndex, target);
        }

        // 手札のクリック。preferFrontTarget が false のときは、向け先が決まらなければ選ばせる（NeedsTarget）
        public QuickPlayResult TryPlayWithoutChoosing(CardData card, bool preferFrontTarget = false, int handIndex = -1)
        {
            if (!_queue.CanSelectCard(card)) return QuickPlayResult.Refused;

            var target = _resolver.ChooseTarget(card, preferFrontTarget);
            if (target == null) return QuickPlayResult.NeedsTarget;

            return _queue.Queue(card, handIndex, target) ? QuickPlayResult.Played : QuickPlayResult.Refused;
        }

        public bool NeedsTargetChoice(CardData card) => _resolver.ChooseTarget(card, false) == null;

        // 何も無い所のクリック
        public void CancelSelection()
        {
            Choice.Clear();
            _queue.CancelPurgeChoice();
        }

        // 実行ボタン。フェーズが変わると司令塔が対象待ちを解く
        public void RequestExecute()
        {
            _queue.RequestExecute();
            Choice.Clear();
        }
    }

    /// <summary>
    /// BattleTargetingDriver.TryPlayWithoutChoosing の結果。NeedsTarget なら対象を選ばせる。
    /// </summary>
    public enum QuickPlayResult
    {
        Played,
        NeedsTarget,
        Refused,
    }
}
