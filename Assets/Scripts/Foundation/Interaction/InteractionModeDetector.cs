namespace ToriStudio.MemoryRogue.Foundation.Interaction
{
    /// <summary>
    /// ホバーが無い端末ではホバーに頼る操作をタップで代わりにする、その判定の唯一の入口。ビルド先ではなく実行環境で決める。
    /// Device Simulator が差し替えるのは UnityEngine.Device.Application だけなので、そちらを見る
    /// （UnityEngine.Application.isMobilePlatform はエディタでは常に false）。
    /// </summary>
    public static class InteractionModeDetector
    {
#if UNITY_EDITOR
        private const string ForceTouchKey = "ToriStudio.MemoryRogue.ForceTouchMode";

        // エディタで、端末に関係なくタッチ版にする（Tools > Interaction > Force Touch Mode）。次の戦闘から効く
        public static bool EditorForceTouch
        {
            get => UnityEditor.EditorPrefs.GetBool(ForceTouchKey, false);
            set => UnityEditor.EditorPrefs.SetBool(ForceTouchKey, value);
        }
#endif

        public static InteractionMode Current
        {
            get
            {
#if UNITY_EDITOR
                if (EditorForceTouch) return InteractionMode.Touch;
#endif
                return UnityEngine.Device.Application.isMobilePlatform ? InteractionMode.Touch : InteractionMode.Pointer;
            }
        }
    }
}
