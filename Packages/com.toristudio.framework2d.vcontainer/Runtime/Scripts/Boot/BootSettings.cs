using UnityEngine;

namespace ToriStudio.Framework2D.VContainer
{
    /// <summary>
    /// 起動のシーンで出すプレハブ（根のスコープ）の指定。アプリごとに違うのはここだけなので、シーンはパッケージが持てる。
    /// アセットはプロジェクトに置き、エディタは設定オブジェクト（ConfigKey）、ビルドは Preloaded Assets で見つける。作成と登録は BootSettingsStore。
    /// </summary>
    internal sealed class BootSettings : ScriptableObject
    {
        internal const string ConfigKey = "ToriStudio.Framework2D.VContainer.BootSettings";

#if !UNITY_EDITOR
        private static BootSettings _current;
#endif

        [Tooltip("RootLifetimeScope を継いだスコープを根に付けたプレハブ。起動のシーンで1つだけ出し、ゲームの間ずっと残る")]
        [SerializeField] private RootLifetimeScopeBase _rootScope;

        internal static BootSettings Current
        {
            get
            {
#if UNITY_EDITOR
                UnityEditor.EditorBuildSettings.TryGetConfigObject(ConfigKey, out BootSettings settings);
                return settings;
#else
                return _current;
#endif
            }
        }

        internal RootLifetimeScopeBase RootScope => _rootScope;

#if !UNITY_EDITOR
        private void OnEnable()
        {
            if (_current == null)
            {
                _current = this;
            }
        }
#endif
    }
}
