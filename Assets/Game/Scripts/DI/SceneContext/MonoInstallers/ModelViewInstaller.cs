using Game.Scripts.MV.Counter.Money;
using Game.Scripts.MV.Counter.Unit;
using Game.Scripts.MV.GameProgressContext;
using Game.Scripts.MV.GameProgressContext.Model;
using Game.Scripts.MV.GameTimerContext;
using Zenject;

namespace Game.Scripts.DI.SceneContext.MonoInstallers
{
    public class ModelViewInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            BindGameProgress();
            BindGameTimer();
            BindCounter();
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
        }
    }
}