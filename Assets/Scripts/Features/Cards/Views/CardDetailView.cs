using UnityEngine;
using ToriStudio.MemoryRogue.Foundation.VisualMotion;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// カーソルを合わせたカードの詳細を画面の空いている所に大きく出すパネル（中身の埋め方は CardView と同じ）。入力は受け取らない。
    /// 切り替えでは枠はそのまま中身だけ入れ替え、閉じるのは少し待つ（カードからカードへ移ると「外れる → 乗る」の順に来るので、
    /// すぐ閉じると一瞬消えてまた開いてガタつく）。
    /// </summary>
    public sealed class CardDetailView : CardView
    {
        [SerializeField] private RectTransform _panel;
        [SerializeField] private LineOpenMotion _openMotion = new LineOpenMotion(0.12f, 0.05f);
        [SerializeField][Min(0f)] private float _hideDelay = 0.12f;

        // 負なら閉じる予定なし
        private float _hideTimer = -1f;

        protected override void OnInitialize()
        {
            base.OnInitialize();
            _openMotion.Bind(_panel);
        }

        protected override void OnUpdate()
        {
            // 処理落ちの直後に大きな値が来ても、開く途中が飛ばないよう1フレームの上限を付ける
            float dt = MotionTimeHelper.Cap(Time.unscaledDeltaTime);

            if (_hideTimer >= 0f)
            {
                _hideTimer -= dt;
                if (_hideTimer < 0f)
                {
                    gameObject.SetActive(false);
                    return;
                }
            }

            _openMotion.Tick(dt);
        }

        public void Show(CardData cardData)
        {
            _hideTimer = -1f;

            if (!gameObject.activeSelf)
            {
                SetCardData(cardData);
                gameObject.SetActive(true);
                _openMotion.Open();
            }
            else if (cardData != CardData)
            {
                SetCardData(cardData);
            }
        }

        public void Hide()
        {
            if (!gameObject.activeSelf || _hideTimer >= 0f) return;
            _hideTimer = _hideDelay;
        }
    }
}
