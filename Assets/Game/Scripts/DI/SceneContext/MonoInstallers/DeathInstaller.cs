using Game.Scripts.Death.UnitContext;
using Game.Scripts.Service.Subscriber;
using Zenject;

namespace Game.Scripts.DI.SceneContext.MonoInstallers
{
    public class DeathInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            BindPlayer();
            BindUnit();
        }

        private void BindPlayer()
        {
            
        }

        private void BindUnit()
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