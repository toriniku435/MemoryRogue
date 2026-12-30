using System;
using UnityEngine;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// 開封結果のカード全体の間合い。1枚ずつ並べ、順にめくり、閉じるときは順に畳む。良いカードほど溜めて、粒も多く出す。
    /// 1枚の動きは ResultCardMotion。めくる順番と、終わったあとの操作は呼び出し側が決める。
    /// </summary>
    [Serializable]
    public sealed class CardRevealMotion
    {
        // シミュレーションはワールド座標なので、カードの位置へ動かしてから出す。無くてもよい
        [SerializeField] private ParticleSystem _burst;

        // 枠が開き切るのを待つ
        [SerializeField][Min(0f)] private float _firstCardDelay = 0.15f;
        [SerializeField][Min(0f)] private float _cardInterval = 0.07f;
        [SerializeField][Min(0f)] private float _cardCloseInterval = 0.015f;
        [SerializeField][Min(0f)] private float _firstRevealDelay = 0.25f;
        [SerializeField][Min(0f)] private float _revealInterval = 0.14f;
        [SerializeField][Min(0f)] private float _rareCharge = 0.35f;
        [SerializeField][Min(0f)] private float _epicCharge = 0.8f;
        [SerializeField][Min(0f)] private float _endDelay = 0.3f;
        [SerializeField][Min(0)] private int _normalBurstCount = 8;
        [SerializeField][Min(0)] private int _rareBurstCount = 30;
        [SerializeField][Min(0)] private int _epicBurstCount = 70;

        [NonSerialized] private bool _isPlaying;
        [NonSerialized] private float _time;
        [NonSerialized] private float _nextReveal;

        // このあと、めくる順に NextReveal を枚数ぶん呼ぶ
        public void Play(int cardCount)
        {
            _isPlaying = true;
            _time = 0f;
            _nextReveal = _firstCardDelay + cardCount * _cardInterval + _firstRevealDelay;
        }

        public void Stop()
        {
            _isPlaying = false;
        }

        // 最後のカードをめくり終えたときに1度だけ true
        public bool Tick(float deltaTime)
        {
            if (!_isPlaying) return false;
            _time += deltaTime;
            if (_time < _nextReveal + _endDelay) return false;
            _isPlaying = false;
            return true;
        }

        public float AppearDelay(int index)
        {
            return _firstCardDelay + index * _cardInterval;
        }

        public float DisappearDelay(int order)
        {
            return order * _cardCloseInterval;
        }

        // tier は 0 = Normal、1 = Rare、2 = Epic
        public void NextReveal(int tier, out float delay, out float charge)
        {
            delay = _nextReveal;
            charge = tier >= 2 ? _epicCharge : (tier == 1 ? _rareCharge : 0f);
            _nextReveal += charge + _revealInterval;
        }

        public void Burst(Vector3 position, int tier, Color color)
        {
            if (_burst == null) return;
            _burst.transform.position = position;
            var emit = new ParticleSystem.EmitParams { startColor = color, applyShapeToPosition = true };
            _burst.Emit(emit, tier >= 2 ? _epicBurstCount : (tier == 1 ? _rareBurstCount : _normalBurstCount));
        }
    }
}
