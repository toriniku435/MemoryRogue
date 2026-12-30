using System;
using System.Collections.Generic;
using UnityEngine;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Features.Cards;

namespace ToriStudio.MemoryRogue.BattleScene.Piles
{
    /// <summary>
    /// 手札のカードの View を持ち、手札の中身に合わせて増やす・減らす・並べる。どの1枚を浮かせるかは呼ぶ側が決め、
    /// 目標位置までの動きは View（BattleCardMotionView）に任せる。
    /// Layout Group を使わないのは、並べ直しのたびに位置を上書きして動きと喧嘩するため。
    /// </summary>
    public sealed class BattleHandLayout
    {
        private const float CardSpacing = 16f;

        // 手札が増えても左右のメモリー表示や実行ボタンにかからないよう、超えたら重ねて詰める（5枚ちょうどの幅）
        private const float MaxRowWidth = 1220f;

        private const float EnterStagger = 0.07f;
        private const float ExitStagger = 0.05f;

        private readonly BattleCardView _prefab;
        private readonly RectTransform _hand;
        private readonly Action<BattleCardView, CardData> _bind;

        // 退場中の View はここにも _pool にも入っていない
        private List<BattleCardView> _views = new List<BattleCardView>();
        private readonly Stack<BattleCardView> _pool = new Stack<BattleCardView>();

        // まとめて動くときの時間差を Sync をまたいで積み上げる
        private float _nextEnterTime;
        private float _nextExitTime;

        public IReadOnlyList<BattleCardView> Views => _views;

        public BattleHandLayout(BattleCardView prefab, RectTransform hand, Action<BattleCardView, CardData> bind)
        {
            _prefab = prefab;
            _hand = hand;
            _bind = bind;
        }

        public int IndexOf(BattleCardView view) => _views.IndexOf(view);

        public bool Contains(BattleCardView view) => _views.Contains(view);

        // インデックスで入れ直すと途中の1枚が抜けたときに末尾の View が消えて見えるので、View とカードの組を保つ。
        // CardData では同じカードの View を区別できないので、avoid（抜けるはずの1枚）は他に候補が無いときだけ残す
        public void Diff(
            IReadOnlyList<CardData> cards,
            HashSet<BattleCardView> avoid,
            List<BattleCardView> entered,
            List<BattleCardView> removed)
        {
            var next = new List<BattleCardView>(cards.Count);
            int cursor = 0;
            foreach (var cardData in cards)
            {
                int match = FindMatch(cardData, cursor, avoid);
                if (match < 0)
                {
                    var view = Rent(cardData);
                    next.Add(view);
                    entered.Add(view);
                    continue;
                }

                for (int k = cursor; k < match; k++)
                {
                    removed.Add(_views[k]);
                }
                // 言語切り替えでも Sync が走るので、残るカードも文字を読み直す
                _views[match].SetCardData(cardData);
                next.Add(_views[match]);
                cursor = match + 1;
            }
            for (int k = cursor; k < _views.Count; k++)
            {
                removed.Add(_views[k]);
            }
            _views = next;
        }

        public void PlayExit(BattleCardView view, CardExitStyle style, Transform destination)
        {
            var to = CardLayoutUtility.ToChildAnchoredPosition(_hand, destination);
            float delay = style == CardExitStyle.Discard ? NextDelay(ref _nextExitTime, ExitStagger) : 0f;
            view.PlayExit(to, style, delay, () =>
            {
                view.SetActive(false);
                _pool.Push(view);
            });
        }

        // 重なるときは右へ行くほど手前（描画順 = 並び順）で、front だけは最前面に出す
        public void Reposition(
            List<BattleCardView> entered,
            Transform enterFrom,
            BattleCardView front,
            Func<BattleCardView, float> liftOf,
            Func<BattleCardView, bool> isSelected)
        {
            int count = _views.Count;
            if (count == 0) return;

            // プレハブ自体を縮小して置いてあるので、見た目の幅はスケールを掛けたもの
            var prefabRect = (RectTransform)_prefab.transform;
            float cardWidth = prefabRect.rect.width * prefabRect.localScale.x;
            float step = cardWidth + CardSpacing;
            if (count > 1 && count * cardWidth + (count - 1) * CardSpacing > MaxRowWidth)
            {
                step = (MaxRowWidth - cardWidth) / (count - 1);
            }
            float startX = -(cardWidth + (count - 1) * step) / 2f + cardWidth / 2f;

            foreach (var view in _views)
            {
                view.transform.SetAsLastSibling();
            }
            if (front != null)
            {
                front.transform.SetAsLastSibling();
            }

            for (int i = 0; i < count; i++)
            {
                var view = _views[i];
                var target = new Vector2(startX + i * step, liftOf.Invoke(view));
                view.SetSelected(isSelected.Invoke(view));

                if (entered != null && entered.Contains(view))
                {
                    view.PlayEnter(
                        CardLayoutUtility.ToChildAnchoredPosition(_hand, enterFrom),
                        target,
                        NextDelay(ref _nextEnterTime, EnterStagger));
                }
                else
                {
                    view.MoveTo(target);
                }
            }
        }

        private int FindMatch(CardData cardData, int cursor, HashSet<BattleCardView> avoid)
        {
            int fallback = -1;
            for (int j = cursor; j < _views.Count; j++)
            {
                if (_views[j].CardData != cardData) continue;
                if (!avoid.Contains(_views[j])) return j;
                if (fallback < 0)
                {
                    fallback = j;
                }
            }
            return fallback;
        }

        private BattleCardView Rent(CardData cardData)
        {
            BattleCardView view;
            if (_pool.Count > 0)
            {
                view = _pool.Pop();
            }
            else
            {
                view = ManagedComponentInitializeHelper.Instantiate(_prefab, _hand);
            }
            _bind.Invoke(view, cardData);
            view.ResetForReuse();
            view.SetActive(true);
            return view;
        }

        private float NextDelay(ref float nextTime, float stagger)
        {
            float now = Time.time;
            nextTime = Mathf.Max(nextTime, now);
            float delay = nextTime - now;
            nextTime += stagger;
            return delay;
        }
    }
}
