using System;

namespace ToriStudio.SceneTransitions
{
    /// <summary>
    /// 次のシーンへ渡すデータの基底。遷移先は継承先のコンストラクタが決めるので、呼び出し側はデータだけを渡せばよい。
    /// </summary>
    public abstract class SceneTransitionData
    {
        // 遷移先のシーン名。Build Settings に登録されている必要がある
        public string Destination { get; }

        protected SceneTransitionData(string destination)
        {
            if (string.IsNullOrEmpty(destination)) throw new ArgumentException("遷移先のシーン名が空です", nameof(destination));
            Destination = destination;
        }
    }
}
