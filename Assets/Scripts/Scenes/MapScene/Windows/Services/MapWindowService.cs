using System;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.WindowHosting;
using ToriStudio.MemoryRogue.Common.Conversation;
using ToriStudio.MemoryRogue.Common.Localization;
using ToriStudio.MemoryRogue.Common.PackageImpl.LocalData;
using ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Run;

namespace ToriStudio.MemoryRogue.MapScene.Windows
{
    /// <summary>
    /// マップのウインドウを作って持ち、開く。ウインドウにはランの値を Func で渡し、書き戻しは RunRule の Action に任せる。
    /// </summary>
    public sealed class MapWindowService : WindowServiceBase
    {
        private readonly MapWindowsContext _context;
        private readonly MapWindowsConnections _connections;

        private WindowHandler<StageRewardShowData> _rewardWindow;
        private WindowHandler<ConversationShowData> _conversationWindow;
        private WindowHandler<FirstBuildShowData> _firstBuildWindow;
        private WindowHandler<EmptyShowData> _enemyDetailWindow;
        private WindowHandler<EmptyShowData> _unitUpgradeWindow;
        private WindowHandler<EmptyShowData> _deckEditWindow;
        private WindowHandler<EmptyShowData> _cardShopWindow;
        private WindowHandler<EmptyShowData> _optionsWindow;
        private WindowHandler<EmptyShowData> _menuWindow;

        // マップで1つを共用する
        public WindowHandler<ConfirmShowData> Confirm { get; private set; }

        private RunState Run => _context.LocalData.Run();

        public MapWindowService(MapWindowsContext context, MapWindowsConnections connections)
            : base(context.WindowHost, context.Views.PopupCanvas)
        {
            _context = context;
            _connections = connections;
        }

        // ほかのウインドウが受け取るので、確認ウインドウが先、敵詳細がコマンドビルドより先、オプションがメニューより先
        protected override void CreateWindows()
        {
            Confirm = Create(new ConfirmDialogInitData());
            _rewardWindow = Create(new StageRewardInitData());
            _conversationWindow = Create(new ConversationInitData());
            _firstBuildWindow = Create(new FirstBuildInitData());
            _enemyDetailWindow = Create(new EnemyDetailInitData(_connections.CurrentStage, _context.AssetLoader));

            _unitUpgradeWindow = Create(new UnitUpgradeInitData(
                () => (Run.Token.Tokens, Run.Unit.MaxHp, Run.Unit.MaxMemory),
                _context.Balance.CreateUnitUpgradeRule(),
                Confirm,
                HandleUnitUpgraded));
            // デッキを組みながら相手を確かめられるよう、同じ敵詳細を重ねて開ける
            _deckEditWindow = Create(new DeckEditInitData(
                () => Run.Deck.OwnedCards,
                () => Run.Deck.Decks,
                () => Run.Deck.ActiveDeckIndex,
                _context.Balance.CreateAutoDeckRule(),
                Confirm,
                _connections.ApplyDeckSaved,
                _enemyDetailWindow.Show,
                HasNextStage));
            _cardShopWindow = Create(new CardShopInitData(
                _context.Balance.ShopPacks,
                _context.Balance.PackPriceMultiplier,
                _context.Balance.CreateSinglePurchaseRule(),
                () => Run.Token.Tokens,
                () => Run.Deck.OwnedCards,
                () => Run.Deck.PurchasedSingles,
                HandleShopPurchased));
            _optionsWindow = Create(new GameOptionsInitData(Confirm));
            _menuWindow = Create(new MenuWindowInitData(
                UiTextKey.Menu,
                Confirm,
                new MenuItemData(
                    UiTextKey.Suspend,
                    _connections.Suspend,
                    confirm: new MenuConfirmData(
                        UiTextKey.SuspendConfirm,
                        UiTextKey.SuspendConfirmDetail,
                        UiTextKey.SuspendOk,
                        UiTextKey.Back)),
                new MenuItemData(UiTextKey.Options, _optionsWindow.Show)));
        }

        public bool HasNextStage()
        {
            return _connections.CurrentStage.Invoke() != null;
        }

        public void OpenEnemyDetail()
        {
            _enemyDetailWindow.Show();
        }

        public void OpenUnitUpgrade()
        {
            _unitUpgradeWindow.Show();
        }

        public void OpenDeckEdit()
        {
            _deckEditWindow.Show();
        }

        public void OpenCardShop()
        {
            _cardShopWindow.Show();
        }

        public void OpenMenu()
        {
            _menuWindow.Show();
        }

        public void ShowReward(StageRewardShowData data)
        {
            _rewardWindow.Show(data);
        }

        // 空ならウインドウは開かない
        public void ShowFirstBuild(CardData[] firstBuild)
        {
            _firstBuildWindow.Show(new FirstBuildShowData(
                firstBuild,
                _context.Balance.FirstBuildPackCount,
                Run.Deck.Deck.Length));
        }

        // 会話が無ければ、会話のウインドウはすぐ next を呼ぶ
        public void PlayConversation(ConversationData conversation, Action next)
        {
            _conversationWindow.Show(new ConversationShowData(conversation, next));
        }

        // マップのトークン表示は、減った分をウインドウの後ろで数え下げる
        private void HandleUnitUpgraded(int tokens, int maxHp, int maxMemory)
        {
            _context.TokenCounter.CountTo(tokens);
            _connections.ApplyUnitUpgrade.Invoke(tokens, maxHp, maxMemory);
        }

        private void HandleShopPurchased(CardData[] purchased, CardData[] singles, int remainingTokens)
        {
            _context.TokenCounter.CountTo(remainingTokens);
            _connections.ApplyShopPurchase.Invoke(purchased, singles, remainingTokens);
        }
    }
}
