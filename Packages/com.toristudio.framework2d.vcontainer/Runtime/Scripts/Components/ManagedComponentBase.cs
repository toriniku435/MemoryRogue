using VContainer;
using ToriStudio.SoundPlayback;

namespace ToriStudio.Framework2D.VContainer
{
    /// <summary>
    /// 画面1枚（ScreenSheet の根）の持ち主か Instantiate した者が、ManagedComponentInitializeHelper でまとめて準備するコンポーネント。
    /// Awake / Start では準備しない（いつ走るかを呼ぶ側で読めるように。ComponentHierarchyTests）。準備の順は決まっていないので、OnInitialize は自分の中で閉じる。
    /// 毎フレームの処理は OnUpdate / OnLateUpdate に書く。Initialize が済むまでは呼ばない（Update は書かない）。
    /// 基底で注入するのは効果音（SePlayer）だけ。ほかに要るものは、その View の Presenter から渡す（基底を何でも取り出せる置き場にしない）
    /// </summary>
    public abstract class ManagedComponentBase : ComponentBase
    {
        public bool IsInitialized { get; private set; }

        // 注入されていなければ（テストで作ったものなど）何も鳴らさない
        protected ISePlayer SePlayer { get; private set; } = NullSePlayer.Instance;

        protected abstract void OnInitialize();

        protected virtual void OnUpdate()
        {
        }

        protected virtual void OnLateUpdate()
        {
        }

        [Inject]
        public void InjectSePlayer(ISePlayer sePlayer)
        {
            SePlayer = sePlayer ?? NullSePlayer.Instance;
        }

        public void Initialize()
        {
            if (IsInitialized) return;
            IsInitialized = true;
            OnInitialize();
        }

        private void Update()
        {
            if (!IsInitialized) return;
            OnUpdate();
        }

        private void LateUpdate()
        {
            if (!IsInitialized) return;
            OnLateUpdate();
        }
    }
}
