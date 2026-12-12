using Game.Scripts.Service.Subscriber;
using Game.Scripts.UnitContext.Death;
using Zenject;

namespace Game.Scripts.DI.SceneContext.MonoInstallers
{
    public class UnitDeathInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container
                .Bind<ISubscriber>()
                .To<LootItemUnitDeath>()
                .AsSingle();
            
            Container
                .Bind<ISubscriber>()
                .To<CounterUnitDeath>()
                .AsSingle();
        }
    }
}