using System;
using ToriStudio.WindowHosting;

namespace Framework2DSample
{
    /// <summary>
    /// 作るときに1回渡すもの。ウインドウはどのシーンから使われているかを知らないので、押されたときにすることは関数で受け取る
    /// </summary>
    public sealed class ResultWindowInitData : WindowInitData<ResultShowData>
    {
        public Action<int> OnBackToTitle { get; }

        public ResultWindowInitData(Action<int> onBackToTitle)
        {
            OnBackToTitle = onBackToTitle;
        }
    }

    /// <summary>
    /// 開くたびに渡すもの
    /// </summary>
    public sealed class ResultShowData : WindowShowData
    {
        public int Score { get; }

        public bool IsBest { get; }

        public ResultShowData(int score, bool isBest)
        {
            Score = score;
            IsBest = isBest;
        }
    }
}
