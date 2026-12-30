using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Cards;

namespace ToriStudio.MemoryRogue.Features.Units
{
    /// <summary>
    /// 敵の1ターン分の行動を組み立て、使うカードを実行する順番に並べて返す。
    /// </summary>
    public interface IEnemyCardPicker
    {
        // 行動しない場合は空を返す（null を返さないこと）
        IReadOnlyList<CardData> Pick(
            IReadOnlyList<CardData> cards,
            int minActionCount,
            int maxActionCount,
            EnemyPickContext context);
    }
}
