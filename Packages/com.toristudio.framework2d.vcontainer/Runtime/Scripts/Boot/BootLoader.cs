using UnityEngine;

namespace ToriStudio.Framework2D.VContainer
{
    /// <summary>
    /// 起動のシーン（BootScene）にただ1つあるもの。BootSettings のプレハブを出すだけで、組み立てと起動はその根のスコープが自分で行う。
    /// 準備してくれる持ち主がまだいない一番初めの部品なので、これだけは Awake で動く。
    /// </summary>
    internal sealed class BootLoader : ComponentBase
    {
        private void Awake()
        {
            var settings = BootSettings.Current;
            if (settings == null || settings.RootScope == null)
            {
                Debug.LogError("起動できません: RootLifetimeScope を継いだスコープを根に付けたプレハブを作り、BootSettings の Root Scope に設定してください", settings);
                return;
            }

            var root = Instantiate(settings.RootScope);
            root.name = settings.RootScope.name;
        }
    }
}
