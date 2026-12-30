using TMPro;
using UnityEngine;

namespace ToriStudio.MemoryRogue.Foundation.Views
{
    /// <summary>
    /// プロジェクト内のテキストはすべてこのクラスを使い、文字列は SetText で渡す（text に直接書かない）。
    /// 全テキスト共通の振る舞いを後から足すときに、ここだけ直せば済むようにするため（CommonTextUsageTests）。
    /// </summary>
    [AddComponentMenu("UI (Canvas)/Common Text")]
    [ExecuteAlways] // 基底クラスにも付いているが、編集中の再描画に必須なので明示しておく
    public class CommonText : TextMeshProUGUI
    {
        // TMP_Text.SetText(string) を隠す。CommonText 型で持っている限り、呼び出しはこちらに来る
        public new void SetText(string value)
        {
            text = value;
        }
    }
}
