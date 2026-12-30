using System;
using ToriStudio.WindowHosting;
using ToriStudio.MemoryRogue.Features.Run;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting
{
    /// <summary>
    /// ユニット強化。開くたびに今のトークンと値を Func で読んで始め、確定したら OnUpgraded で伝える。
    /// 強化の状態（モデル）はウインドウのもので、ランの状態は渡さない。
    /// </summary>
    public sealed class UnitUpgradeInitData : WindowInitData<EmptyShowData>, ICatalogWindowData
    {
        public Func<(int Tokens, int MaxHp, int MaxMemory)> GetCurrent { get; }

        public WindowId Id => WindowId.UnitUpgrade;

        public UnitUpgradeRule Rule { get; }

        public WindowHandler<ConfirmShowData> Confirm { get; }

        // 残りトークン, 最大HP, メモリー上限
        public Action<int, int, int> OnUpgraded { get; }

        public UnitUpgradeInitData(
            Func<(int Tokens, int MaxHp, int MaxMemory)> getCurrent,
            UnitUpgradeRule rule,
            WindowHandler<ConfirmShowData> confirm,
            Action<int, int, int> onUpgraded)
        {
            GetCurrent = getCurrent;
            Rule = rule;
            Confirm = confirm;
            OnUpgraded = onUpgraded;
        }
    }
}
