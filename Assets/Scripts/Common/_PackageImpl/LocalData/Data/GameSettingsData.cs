using System;
using ToriStudio.MemoryRogue.Common.Settings;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.LocalData
{
    /// <summary>
    /// 設定ファイル（settings.json）の中身。JsonUtility で読み書きするので、フィールドは public のまま。
    /// JsonUtility は無い項目を触らないので、項目を足すときは既定値を書いておけば古いファイルもその値で読める。
    /// </summary>
    [Serializable]
    public sealed class GameSettingsData
    {
        // 2: 音量・言語・画面モード・チュートリアルを見たか、を足した（1 のファイルはそれぞれ既定値で読める）
        public const int CurrentVersion = 2;

        public int version = CurrentVersion;

        public float battleSpeed = GameSettings.DefaultBattleSpeed;

        // 0〜1
        public float bgmVolume = 1f;
        public float seVolume = 1f;

        // 空なら既定の選び方
        public string locale = "";

        public bool fullscreen = true;

        // ユーザーデータの削除で戻る
        public bool tutorialSeen;
    }
}
