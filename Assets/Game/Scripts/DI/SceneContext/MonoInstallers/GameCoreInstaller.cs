using Game.Scripts.GameCoreContext;
using Game.Scripts.GameCoreContext.Ended;
using Game.Scripts.GameCoreContext.Ended.Aggregator;
using Game.Scripts.GameCoreContext.Ended.Display;
using Game.Scripts.Service.Subscriber;
using Game.Scripts.UI.TabContext;
using UnityEngine;
using Zenject;

namespace Game.Scripts.DI.SceneContext.MonoInstallers
{
    public class GameCoreInstaller : MonoInstaller
    {
        [SerializeField] private DisplayGameEnded _displayEnded;
        [SerializeField] private DisplayTitleContextGameEnded _displayTitleContext;
        [SerializeField] private Transform _containerResourceView;
        
        public override void InstallBindings()
        {
            BindPaused();
            BindResumed();
            BindEnded();
            BindAggregator();
            
            Container
                .BindInterfacesAndSelfTo<GameCore>() 
                .AsSingle();
        }

        private void BindPaused()
        {
            
        }

        private void BindResumed()
        {
            
        }

        private void BindEnded()
        {
            Container
                .Bind<ISubscriber>()
                .To<LevelCompletionGameEnded>()
                .AsCached();
            
            Container
                .Bind<ISubscriber>()
                .To<PlayerDeathGameEnded>()
                .AsCached();
            
            Container
                .Bind<ISubscriber>()
                .To<PausedGameEnded>()
                .AsCached();
            
            Container
                .Bind<ISubscriber>()
                .To<OpenerDisplayGameEnded>()
                .AsCached()
                .WithArguments(_displayEnded);

            Container
                .Bind<ISubscriber>()
                .To<GlobalLevelResolverGameEnded>()
                .AsCached();
        }

        private void BindAggregator()
        {
            Container
                .Bind<ISubscriber>()
                .To<FilingDisplayGameEndedAggregator>()
                .AsCached()
                .WithArguments(_displayEnded, _displayTitleContext);

            Container
                .Bind<ISubscriber>()
                .To<ResourceViewRewardDisplayGameEndedAggregator>()
                .AsCached()
                .WithArguments(_containerResourceView);
        }
    }
}