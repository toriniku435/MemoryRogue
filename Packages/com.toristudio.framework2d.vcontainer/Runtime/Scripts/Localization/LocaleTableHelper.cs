using System;
using UnityEngine;
using UnityEngine.Localization.Settings;

namespace ToriStudio.Framework2D.VContainer
{
    /// <summary>
    /// Localization の文字列テーブルが引ける状態かを答え、引けるまで待って処理を呼ぶ。
    /// どのテーブルをどう引くかはアプリのもので、ここは読み込みの待ち合わせだけを受け持つ。
    /// </summary>
    public static class LocaleTableHelper
    {
        // 文字列の取得は同期で、未読のテーブルはその場で待つ（WaitForCompletion）。WebGL はその同期待ちができずに例外になるので、
        // 初期化が終わるまで待つ必要がある。ほかのプラットフォームはタイミングを変えないよう待たない
        public static bool MustWaitForTables =>
            Application.platform == RuntimePlatform.WebGLPlayer
            && !LocalizationSettings.InitializationOperation.IsDone;

        // 待つ必要がなければ今すぐ呼ぶ。言語を切り替えた直後も読み込みが走る
        public static void WhenTablesReady(Action action)
        {
            if (!MustWaitForTables)
            {
                action.Invoke();
                return;
            }
            LocalizationSettings.InitializationOperation.Completed += _ => action.Invoke();
        }
    }
}
