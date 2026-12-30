using UnityEngine;
using VContainer;
using ToriStudio.MemoryRogue.Common.PackageImpl.SceneTransition;
using ToriStudio.MemoryRogue.Features.Run;
using ToriStudio.MemoryRogue.Features.Run.Challenge;
using ToriStudio.MemoryRogue.TitleScene.Models;
using ToriStudio.MemoryRogue.TitleScene.Presenters;
using ToriStudio.MemoryRogue.TitleScene.ScriptableObjects;
using ToriStudio.MemoryRogue.TitleScene.Services;
using ToriStudio.MemoryRogue.TitleScene.UseCase;
using ToriStudio.MemoryRogue.TitleScene.Views;

namespace ToriStudio.MemoryRogue.TitleScene.Scope
{
    /// <summary>
    /// タイトルシーンのコンポジションルート（登録だけ）。何を開くかは TitleModePresenter、ウインドウは TitleWindowService、
    /// ランの開始・再開・破棄は TitleRunUseCase、記録は TitleRecordModel、始める順番は TitleSceneEntry。
    /// </summary>
    public sealed class TitleSceneLifetimeScope : GameSceneLifetimeScope<TitleSceneTransitionData, TitleSceneEntry, TitleSceneViewHolder>
    {
        [Header("Data")]
        [SerializeField] private RunBalance _balance;
        [SerializeField] private CardCollectionData _cardCollection;
        [SerializeField] private EnemyCollectionData _enemyCollection;
        [SerializeField] private EndlessBalance _endlessBalance;
        [SerializeField] private ChallengeCatalog _challengeCatalog;

        protected override void ConfigureScene(IContainerBuilder builder)
        {
            builder.RegisterInstance(_balance);
            builder.RegisterInstance(_endlessBalance);
            builder.RegisterInstance(_challengeCatalog);
            builder.RegisterInstance(_cardCollection);
            builder.RegisterInstance(_enemyCollection);

            builder.Register<TitleRunUseCase>(Lifetime.Scoped);
            builder.Register<TitleRecordModel>(Lifetime.Scoped);
            builder.Register<TitleWindowService>(Lifetime.Scoped);
            builder.Register<TitleModePresenter>(Lifetime.Scoped);
        }
    }
}
