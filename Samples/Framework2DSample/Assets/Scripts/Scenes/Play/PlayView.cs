using System;
using UnityEngine;
using UnityEngine.UI;
using ToriStudio.Framework2D.VContainer;

namespace Framework2DSample
{
    /// <summary>
    /// 数と残り時間の表示。毎フレームの時間も知らせる（Update は書かず、基底の OnUpdate を使う）
    /// </summary>
    public sealed class PlayView : ManagedComponentBase
    {
        [SerializeField] private Text _countText;
        [SerializeField] private Text _timeText;

        public event Action<float> Ticked;

        protected override void OnInitialize()
        {
        }

        protected override void OnUpdate()
        {
            Ticked?.Invoke(Time.deltaTime);
        }

        public void Show(int count, float remainingSeconds)
        {
            _countText.text = count.ToString();
            _timeText.text = $"TIME  {remainingSeconds:0.0}";
        }
    }
}
