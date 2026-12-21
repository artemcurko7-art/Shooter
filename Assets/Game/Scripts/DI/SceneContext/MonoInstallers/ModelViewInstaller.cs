using Game.Scripts.MV.Counter.GlobalLevel;
using Game.Scripts.MV.Counter.Money;
using Game.Scripts.MV.Counter.Unit;
using Game.Scripts.MV.GameProgressContext;
using Game.Scripts.MV.GameProgressContext.Model;
using Game.Scripts.MV.GameTimerContext;
using Game.Scripts.MV.GlobalLevelContext.Experience.View;
using Game.Scripts.MV.GlobalLevelContext.Upped;
using Game.Scripts.Service.Subscriber;
using UnityEngine;
using Zenject;

namespace Game.Scripts.DI.SceneContext.MonoInstallers
{
    public class ModelViewInstaller : MonoInstaller
    {
        [SerializeField] private GlobalLevelExperienceBar _globalLevelExperienceBar;
        [SerializeField] private DisplayLevelUpped _displayLevelUpped;
        [SerializeField] private Transform _levelUppedContainer;
        
        public override void InstallBindings()
        {
            BindGameProgress();
            BindGameTimer();
            BindCounter();
            BindGlobalLevel();
        }

        private void BindGameProgress()
        {
            Container
                .BindInterfacesTo<GameProgress>()
                .AsSingle();
        }

        private void BindGameTimer()
        {
            Container
                .BindInterfacesTo<GameTimer>()
                .AsSingle();
        }

        private void BindCounter()
        {
            Container
                .BindInterfacesAndSelfTo<CoinCounter>()
                .AsSingle();
            
            Container
                .BindInterfacesAndSelfTo<UnitCounter>()
                .AsSingle();
            
            Container
                .BindInterfacesAndSelfTo<GlobalLevelCounter>()
                .AsSingle();
        }

        private void BindGlobalLevel()
        {
            Container
                .Bind<ILevelUpAnimationSource>()
                .To<GlobalLevelExperienceBar>()
                .FromInstance(_globalLevelExperienceBar)
                .AsSingle();

            Container
                .Bind<ISubscriber>()
                .To<DisplayOpenedLevelUpAnimationSource>()
                .AsCached()
                .WithArguments(_displayLevelUpped);
            
            Container
                .Bind<ISubscriber>()
                .To<ResourceViewRewardDisplayLevelUpped>()
                .AsCached()
                .WithArguments(_levelUppedContainer);
        }
    }
}