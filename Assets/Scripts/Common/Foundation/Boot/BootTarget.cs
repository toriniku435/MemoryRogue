namespace ToriStudio.MemoryRogue.Common.Boot
{
    /// <summary>
    /// 起動の後に入る最初の画面。リリースではいつもタイトルで、エディタではエディタ側（BootPlayModeSetup）が EditorKey に書いておく。
    /// </summary>
    public static class BootTarget
    {
        // SessionState はドメインリロードを越えて残るので、再生を始めるときのリロードの後でも読める
        public const string EditorKey = "ToriStudio.MemoryRogue.BootTarget";

        public static string SceneName
        {
            get
            {
#if UNITY_EDITOR
                var name = UnityEditor.SessionState.GetString(EditorKey, string.Empty);
                if (!string.IsNullOrEmpty(name)) return name;
#endif
                return PackageImpl.SceneTransition.SceneName.Title;
            }
        }
    }
}
