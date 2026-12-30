using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// カードの効果1つ。使う側（UseCase）は Execute を呼ぶだけで、どちら側に効くかや説明文の数値もここで答える。
    /// </summary>
    public interface ICardEffect
    {
        // 相手側に作用するか（攻撃・ウイルスは true、ブロック・強化は false）。どちら側のユニットを選べるかの判断に使い、
        // 実際に選べるか（生きているかなど）は使う側が決める
        bool TargetsOpponent { get; }

        // 相手側の生きているユニット全員に作用するか。対象の選び方は変わらず、実行する側が全員分 Execute を呼ぶ
        bool TargetsAllOpponents { get; }

        // 敵が使うとき、行動する側が一番弱っている味方を target に渡すか。false なら target はいつもどおりプレイヤー
        bool ChoosesAlly { get; }

        void Execute(UnitStatusModel user, UnitStatusModel target);

        // 説明文（CardDescription の Smart String）の {damage} などに差し込む数値。名前は効果ごとに固有にし、1つのカードの中でぶつけない
        void AddDescriptionValues(IDictionary<string, object> values);
    }
}