using System;
using UnityEngine;
using ToriStudio.MemoryRogue.Features.Cards;

namespace ToriStudio.MemoryRogue.BattleScene.Monitor
{
    /// <summary>
    /// モニターの View（指したカードの詳細と行動中のログ。同じ場所に出る）。
    /// ViewHolder の中で Inspector から設定し、BattleMonitorFacade だけが使う
    /// </summary>
    [Serializable]
    public sealed class MonitorViews
    {
        [SerializeField] private CardDetailView _cardDetail;
        [SerializeField] private BattleLogFeedView _logFeed;

        public CardDetailView CardDetail => _cardDetail;
        public BattleLogFeedView LogFeed => _logFeed;
    }
}
