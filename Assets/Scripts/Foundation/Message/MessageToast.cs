using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Foundation.Views;
using ToriStudio.MemoryRogue.Foundation.VisualMotion;

namespace ToriStudio.MemoryRogue.Foundation.Message
{
    /// <summary>
    /// 画面上部にノイズ混じりで出て少しで消える通知。操作の邪魔をしないのが一番の要件なので、ぼかさず入力も受けない
    /// （GraphicRaycaster を付けず、raycastTarget を切ってある）。システムのシートなので、どのウインドウより上に出る。
    /// シーンが切り替わったら即座に消す（読み込みは遷移の覆いの下なので見えない）。演出の計算は VisualMotion に任せる。
    /// 背景は Layout Group で文の長さに合わせて伸びるので、動かすのは外側の _slider と _panel のスケールだけにして競合させない。
    /// </summary>
    [RequireComponent(typeof(Canvas))]
    public sealed class MessageToast : ManagedComponentBase
    {
        // unscaledDeltaTime には上限が無く、処理落ちの直後に大きな値が来ると出現も表示時間も1フレームで飛ばされる
        private const float MaxFrameTime = 1f / 15f;

        private static MessageToast _instance;

        [SerializeField] private CommonText _text;
        // デコード中に文字数が変わっても幅が揺れないよう、最終的な文字列の幅で固定する
        [SerializeField] private LayoutElement _textLayout;
        // _text の子。未設定でもよい
        [SerializeField] private CommonText[] _ghostTexts;
        [SerializeField] private ToastMotion _motion = new ToastMotion();

        private readonly StringBuilder _scrambleBuilder = new StringBuilder();
        private string _message = string.Empty;

        protected override void OnInitialize()
        {
            _instance = this;
            _motion.Bind(_ghostTexts);
            // 常駐するのはこのオブジェクトだけなので、購読もここで1度だけ行う
            SceneManager.sceneLoaded -= HandleSceneLoaded;
            SceneManager.sceneLoaded += HandleSceneLoaded;
            HideImmediate();
        }

        // 演出の速さが timeScale に引きずられないよう、実時間で進める
        protected override void OnUpdate()
        {
            if (_motion.Tick(MotionTimeHelper.Cap(Time.unscaledDeltaTime, MaxFrameTime)))
            {
                gameObject.SetActive(false);
                return;
            }

            ApplyText();
        }

        // 起動前（EditMode のテストなど）は何もしない
        public static void Show(string message)
        {
            if (_instance == null) return;
            _instance.ShowInternal(message);
        }

        // ドメインリロードを切った状態で Play し直しても、前回の購読が残らないように
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            SceneManager.sceneLoaded -= HandleSceneLoaded;
            _instance = null;
        }

        private static void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (_instance != null)
            {
                _instance.HideImmediate();
            }
        }

        private void HideImmediate()
        {
            _message = string.Empty;
            gameObject.SetActive(false);
        }

        private void ShowInternal(string message)
        {
            _message = message ?? string.Empty;
            FixTextWidth();
            bool isVisible = gameObject.activeSelf;
            gameObject.SetActive(true);
            _motion.Play(isVisible);
            ApplyText();
        }

        private void FixTextWidth()
        {
            if (_textLayout == null) return;
            _textLayout.preferredWidth = _text.GetPreferredValues(_message).x;
        }

        private void ApplyText()
        {
            float decoded = _motion.DecodeProgress;
            SetText(decoded < 1f ? TextScrambleHelper.Decode(_message, decoded, _scrambleBuilder) : _message);
        }

        private void SetText(string text)
        {
            _text.SetText(text);
            if (_ghostTexts == null) return;
            foreach (var ghost in _ghostTexts)
            {
                if (ghost != null)
                {
                    ghost.SetText(text);
                }
            }
        }
    }
}
