using System.Collections.Generic;
using R3;

namespace ToriStudio.MemoryRogue.Features.Battle
{
    /// <summary>
    /// 実行待ちのカードの並び。上限があり、並び順そのものが意味を持つ（入れ替えられる）ので、CardPileModel とは別のモデルにしてある。
    /// 実行の求めを知らせるだけで、実際に進めるのは画面の側
    /// </summary>
    public sealed class ExecutionQueueModel
    {
        private readonly List<QueuedCard> _cards = new List<QueuedCard>();
        private readonly int _maxCount;

        // 表示も判定も常にリスト全体を見るので、追加・削除・並べ替えを区別せず1本の通知にしている
        private readonly Subject<Unit> _changed = new Subject<Unit>();
        public Observable<Unit> Changed => _changed;

        // 求める側（UseCase）と進める側（画面）が互いを知らずに済むよう、両者が触るこのモデルに置いてある
        private readonly Subject<Unit> _executeRequested = new Subject<Unit>();
        public Observable<Unit> ExecuteRequested => _executeRequested;

        // 積んだときだけ。戻した・実行した・並べ替えたときは来ない（チュートリアルが「積んだ」を待つため）
        private readonly Subject<Unit> _queued = new Subject<Unit>();
        public Observable<Unit> Queued => _queued;

        public IReadOnlyList<QueuedCard> Cards => _cards;
        public int Count => _cards.Count;
        public int MaxCount => _maxCount;
        public bool IsFull => _cards.Count >= _maxCount;

        public ExecutionQueueModel(int maxCount)
        {
            _maxCount = maxCount;
        }

        public bool TryAdd(QueuedCard queued)
        {
            if (IsFull) return false;

            _cards.Add(queued);
            _changed.OnNext(Unit.Default);
            _queued.OnNext(Unit.Default);
            return true;
        }

        // 範囲外なら null を返し、空リストへの実行要求もここで吸収する
        public QueuedCard RemoveAt(int index)
        {
            if (!IsInRange(index)) return null;

            var queued = _cards[index];
            _cards.RemoveAt(index);
            _changed.OnNext(Unit.Default);
            return queued;
        }

        // 端のカードは片側が範囲外になるので、その場合は何もしない
        public void Swap(int index, int otherIndex)
        {
            if (!IsInRange(index) || !IsInRange(otherIndex) || index == otherIndex) return;

            (_cards[index], _cards[otherIndex]) = (_cards[otherIndex], _cards[index]);
            _changed.OnNext(Unit.Default);
        }

        public void Clear()
        {
            if (_cards.Count == 0) return;

            _cards.Clear();
            _changed.OnNext(Unit.Default);
        }

        public void RequestExecute()
        {
            _executeRequested.OnNext(Unit.Default);
        }

        private bool IsInRange(int index)
        {
            return index >= 0 && index < _cards.Count;
        }
    }
}
