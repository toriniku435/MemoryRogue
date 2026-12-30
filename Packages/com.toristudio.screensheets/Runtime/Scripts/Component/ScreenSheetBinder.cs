using UnityEngine;

namespace ToriStudio.ScreenSheets
{
    /// <summary>
    /// あとから生成されてシートの配下に入るプレハブのルートに付ける。有効になるたびに、属するシートの今の番号へ配下を書き換える。
    /// Canvas や Renderer を持ち ScreenSheet を持たないプレハブには付けておくこと。
    /// </summary>
    [DisallowMultipleComponent]
    internal sealed class ScreenSheetBinder : MonoBehaviour
    {
        private void OnEnable()
        {
            var sheet = GetComponentInParent<ScreenSheet>(true);
            if (sheet != null)
            {
                sheet.ApplyTo(gameObject);
            }
        }
    }
}
