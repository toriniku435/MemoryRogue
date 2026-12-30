using System;
using R3;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting;

namespace ToriStudio.MemoryRogue.BattleScene.Monitor
{
    /// <summary>
    /// モニター（カードの詳細と行動中のログ）の窓口。Shared のバトルログを文章にして見せる Presenter を作る。
    /// ログを書くのは司令塔の側（Scope の BattleLogRecorder）で、ここは読むだけ。ほかのモジュールには何も頼まないので Connections は持たない。
    /// </summary>
    public sealed class BattleMonitorFacade : IDisposable
    {
        private readonly BattleMonitorContext _context;
        private readonly BattleLogFormatter _formatter = new BattleLogFormatter();
        private readonly PresenterGroup _presenters = new PresenterGroup();

        private BattleLogFeedPresenter _feed;

        public int LogCount => _context.Log.Entries.Count;
        public Observable<Unit> LogAdded => _context.Log.Added.AsUnitObservable();

        public BattleMonitorFacade(BattleMonitorContext context)
        {
            _context = context;
        }

        public void Initialize()
        {
            _presenters.Add(new BattleCardDetailPresenter(
                _context.Preview,
                _context.PendingCard,
                _context.Views.CardDetail));
            _feed = _presenters.Add(new BattleLogFeedPresenter(_context.Log, _context.Views.LogFeed, _formatter));
        }

        public void Dispose()
        {
            _presenters.Dispose();
        }

        public BattleLogLine LogLineAt(int index) => _formatter.Format(_context.Log.Entries[index]);

        // 開け閉めは司令塔が決める（実行が始まったら開き、次のプレイヤーの番で閉じる）
        public void OpenLiveLog() => _feed?.Open();

        public void CloseLiveLog() => _feed?.Close();
    }
}
