using System;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace ToriStudio.Framework2D.VContainer
{
    /// <summary>
    /// シーンの Entry の基底。シーンへの入り方（SceneEnterSequence）がコンテナから引き、EnterAsync が終わるまで遷移の覆いは外れない。
    /// シートを有効にして View を準備し、シーン固有の順番（ウインドウを作って揃うまで待つことも含む）を OnEnterAsync で行い、最後に OnEntered（アプリの全シーンに共通の「入り終わった後のこと」。中間の基底が sealed で書く。ゲームなら BGM）を行う。見えてから動き出すもの（登場の演出、最初に開くウインドウ）は OnRevealed で始める。
    /// EnterAsync は virtual にしない: 派生が準備と入り終わった後のことを飛ばせないように。スコープは TEntry を SceneEntryBase に限るので、迂回もできない
    /// </summary>
    public abstract class SceneEntryBase : ISceneEntry
    {
        private readonly SceneEntryContext _context;

        protected SceneEntryBase(SceneEntryContext context)
        {
            _context = context;
        }

        protected abstract UniTask OnEnterAsync(CancellationToken token);

        // OnEnterAsync が済んだあと、覆いが外れる前に呼ばれる
        protected virtual void OnEntered()
        {
        }

        // Presenter は Entry を引いたときに作られているが、コンストラクタは受け取って覚えるだけなので、View を使うのは OnEnterAsync の Initialize から（準備の後）
        public async UniTask EnterAsync(CancellationToken token)
        {
            var screenSheet = _context.ScreenSheet;
            if (screenSheet == null) throw new InvalidOperationException($"{GetType().Name}: シーンのスコープに Screen Sheet が設定されていないので入らない（画面が描かれない）");

            screenSheet.Activate();
            ManagedComponentInitializeHelper.InjectAndInitializeUnder(screenSheet.gameObject, _context.Resolver);

            await OnEnterAsync(token);
            OnEntered();
        }

        public abstract void OnRevealed();
    }
}
