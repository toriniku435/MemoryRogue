using System;
using System.Collections.Generic;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.WindowHosting;
using ToriStudio.MemoryRogue.Common.Localization;
using ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting;
using ToriStudio.MemoryRogue.Features.Cards;

namespace ToriStudio.MemoryRogue.BattleScene.Windows
{
    /// <summary>
    /// 戦闘のウインドウ（確認・オプション・メニュー・ログ・捨て札とパージの一覧）を作って持ち、開く。
    /// 戦闘は、どのウインドウが開いている間も止めない。
    /// </summary>
    public sealed class BattleWindowService : WindowServiceBase
    {
        private readonly BattleWindowsConnections _connections;

        private WindowHandler<EmptyShowData> _optionsWindow;
        private WindowHandler<EmptyShowData> _menuWindow;
        private WindowHandler<BattleLogShowData> _logWindow;
        private WindowHandler<BattlePileShowData> _pileWindow;

        // オプション・あきらめる・チュートリアルのスキップで共用する
        public WindowHandler<ConfirmShowData> Confirm { get; private set; }

        public BattleWindowService(BattleWindowsContext context, BattleWindowsConnections connections)
            : base(context.WindowHost, context.Views.PopupCanvas)
        {
            _connections = connections;
        }

        // ほかのウインドウが受け取るので、確認ウインドウが先、オプションがメニューより先
        protected override void CreateWindows()
        {
            Confirm = Create(new ConfirmDialogInitData());
            _optionsWindow = Create(new GameOptionsInitData(Confirm));
            _menuWindow = Create(new MenuWindowInitData(
                UiTextKey.Menu,
                Confirm,
                new MenuItemData(UiTextKey.Options, _optionsWindow.Show),
                new MenuItemData(
                    UiTextKey.GiveUp,
                    _connections.OnSurrenderRequested,
                    MenuItemStyle.Danger,
                    confirm: new MenuConfirmData(
                        UiTextKey.GiveUpConfirm,
                        UiTextKey.GiveUpConfirmDetail,
                        UiTextKey.GiveUp,
                        UiTextKey.Back))));
            _logWindow = Create(new BattleLogInitData());
            _pileWindow = Create(new BattlePileInitData());
        }

        public void OpenMenu() => _menuWindow.Show();

        public void OpenLog(BattleLogShowData log) => _logWindow.Show(log);

        public void OpenDiscardPile(IReadOnlyList<CardData> cards)
        {
            _pileWindow.Show(new BattlePileShowData(BattlePileKind.Discard, cards));
        }

        public void OpenPurge(IReadOnlyList<CardData> cards)
        {
            _pileWindow.Show(new BattlePileShowData(BattlePileKind.Purge, cards));
        }

        // ほかの確認の途中なら尋ねず、スキップしなかったことにする
        public void ConfirmTutorialSkip(Action onSkip, Action onCancel)
        {
            if (Confirm.IsOpen)
            {
                onCancel.Invoke();
                return;
            }
            Confirm.Show(new ConfirmShowData(
                LocalizationHelper.GetUiText(UiTextKey.TutorialSkipConfirm),
                LocalizationHelper.GetUiText(UiTextKey.TutorialSkipBattleDetail),
                LocalizationHelper.GetUiText(UiTextKey.TutorialSkipOk),
                LocalizationHelper.GetUiText(UiTextKey.Back),
                onSkip,
                onCancel));
        }
    }
}
