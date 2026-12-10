using Game.Scripts.GameCoreContext;
using Game.Scripts.GameCoreContext.Ended;
using Game.Scripts.Service.Subscriber;
using Game.Scripts.UI.TabContext;
using UnityEngine;
using Zenject;

namespace Game.Scripts.DI.SceneContext.MonoInstallers
{
    public class GameCoreInstaller : MonoInstaller
    {
        [SerializeField] private DisplayGameCoreEnded _displayEnded;
        
        public override void InstallBindings()
        {
            BindPaused();
            BindResumed();
            BindEnded();
            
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
                .To<LevelCompletionGameCoreEnded>()
                .AsCached();
            
            Container
                .Bind<ISubscriber>()
                .To<PlayerDeathGameCoreEnded>()
                .AsCached();
            
            Container
                .Bind<ISubscriber>()
                .To<PausedGameCoreEnded>()
                .AsCached();
            
            Container
                .Bind<ISubscriber>()
                .To<OpenerDisplayGameCoreEnded>()
                .AsCached()
                .WithArguments(_displayEnded);
        }
    }
}