using System.Diagnostics;
using UnityEngine;

namespace ToriStudio.MemoryRogue.Foundation.Logging
{
    /// <summary>
    /// 進み具合を追うための、開発中だけのログ。リリースビルドでは呼び出しが引数ごと消える。
    /// リリースでも手掛かりにしたいエラー・警告・例外は受け持たず、UnityEngine.Debug をそのまま使う。
    /// </summary>
    public static class GameLog
    {
        // 引数の式も実行されなくなるので、状態を変える処理を引数に書かないこと
        [HideInCallstack]
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD")]
        public static void Info(string message)
        {
            UnityEngine.Debug.Log(message);
        }
    }
}
