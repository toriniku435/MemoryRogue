using UnityEngine;
using UnityEngine.Localization.Settings;

namespace ToriStudio.MemoryRogue.Foundation.Settings
{
    /// <summary>
    /// 設定のうちエンジンの状態に当てるもの（画面モード・言語・フレームレート）を当てる入口。起動時とオプションの反映で呼ぶ。
    /// 音量はここでは当てない（SoundPlayer.ApplyVolumeSettings が伝える）。
    /// </summary>
    public static class GameSettingsApplier
    {
        private const int BaseFrameRate = 60;

        // 画面より一回り小さい中で、いちばん大きい 16:9
        private static readonly Vector2Int[] WindowedSizes =
        {
            new Vector2Int(1920, 1080),
            new Vector2Int(1600, 900),
            new Vector2Int(1280, 720),
        };

        // ブラウザはフルスクリーンをユーザー操作からしか許さず、Unity はその要求を次のクリックまで持ち越すので、
        // 起動時に当てると最初のクリックで突然フルスクリーンになる。WebGL ではページ側のボタンに任せる
        public static bool CanChangeDisplay => Application.platform != RuntimePlatform.WebGLPlayer;

        // モバイルは vSyncCount を無視し、既定（-1）だと 30fps になって格子に刻む移動がガタつくので明示する。
        // リフレッシュレートが 60 の倍数なら 60、そうでなければその値（90Hz に 60 は間隔が揃わない）。デスクトップでは無視される
        public static void ApplyFrameRate()
        {
            int refreshRate = Mathf.RoundToInt((float)Screen.currentResolution.refreshRateRatio.value);
            Application.targetFrameRate = refreshRate <= 0 || refreshRate % BaseFrameRate == 0
                ? BaseFrameRate
                : refreshRate;
        }

        // エディタと WebGL では何もしない（Game ビューの大きさは変えられない）
        public static void ApplyDisplay(GameSettings settings)
        {
            if (Application.isEditor || !CanChangeDisplay) return;

            int displayWidth = Display.main.systemWidth;
            int displayHeight = Display.main.systemHeight;
            if (settings.Fullscreen)
            {
                if (Screen.fullScreenMode == FullScreenMode.FullScreenWindow) return;
                Screen.SetResolution(displayWidth, displayHeight, FullScreenMode.FullScreenWindow);
                return;
            }

            if (Screen.fullScreenMode == FullScreenMode.Windowed) return;
            // 画面いっぱいの大きさのウインドウは枠がはみ出して扱いにくいので、一回り小さいものを選ぶ
            var size = WindowedSizes[WindowedSizes.Length - 1];
            foreach (var candidate in WindowedSizes)
            {
                if (candidate.x < displayWidth && candidate.y < displayHeight)
                {
                    size = candidate;
                    break;
                }
            }
            Screen.SetResolution(size.x, size.y, FullScreenMode.Windowed);
        }

        // 初期化の完了の通知の中からは呼ばないこと: 初期化を待つ呼び出しの途中で入れ子になって例外になる
        public static void ApplyLocale(GameSettings settings)
        {
            string code = settings.LocaleCode;
            if (string.IsNullOrEmpty(code) || !LocalizationSettings.InitializationOperation.IsDone) return;

            var locale = LocalizationSettings.AvailableLocales.GetLocale(code);
            if (locale == null)
            {
                Debug.LogWarning($"言語 {code} がありません。今の言語のままにします");
                return;
            }
            if (LocalizationSettings.SelectedLocale != locale)
            {
                LocalizationSettings.SelectedLocale = locale;
            }
        }
    }
}
