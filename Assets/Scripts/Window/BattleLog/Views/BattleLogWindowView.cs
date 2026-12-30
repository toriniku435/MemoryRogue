using UnityEngine;
using ToriStudio.MemoryRogue.Foundation.Views;

namespace ToriStudio.MemoryRogue.Window.BattleLog.Views
{
    /// <summary>
    /// 戦闘開始からの全ログのウインドウ（BattleLogWindow.prefab）。行は CommonScrollList で見えている分だけ作る。
    /// 開閉と背後のぼかしは WindowTransition、閉じるかどうかは Presenter が決める（ここは閉じたいことを伝えるだけ）。
    /// </summary>
    public sealed class BattleLogWindowView : ClosableWindowViewBase
    {
        [SerializeField] private CommonText _titleText;
        [SerializeField] private CommonScrollList _list;

        public CommonScrollList List => _list;

        public void SetTexts(string title, string closeLabel)
        {
            _titleText.SetText(title);
            SetCloseText(closeLabel);
        }
    }
}
