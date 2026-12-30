using UnityEngine;

namespace ToriStudio.MemoryRogue.Features.Units
{
    /// <summary>
    /// ユニットの見た目の差し替え口。アイドルを流し続け、行動・被弾は1回でアイドルへ戻る、を実装側が受け持つ。
    /// 呼ぶ側は何が起きたかだけを伝え、コマ送りか Live2D かは知らない。実装は UnitVisualDefinition.Create が作る。
    /// </summary>
    public interface IUnitVisual
    {
        // 倒れている間は無視してよい
        void PlayAction();

        void PlayHit();

        // 倒れている間はアイドルを止める
        void SetDefeated(bool isDefeated);

        // 白で元の色
        void SetColor(Color color);
    }
}
