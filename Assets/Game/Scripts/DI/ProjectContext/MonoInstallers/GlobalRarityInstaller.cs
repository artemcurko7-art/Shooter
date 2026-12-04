using Game.Scripts.Common.Classes.Rarity;
using Zenject;

namespace Game.Scripts.DI.ProjectContext.MonoInstallers
{
    public class GlobalRarityInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container
                .Bind<IRarityData>()
                .To<RarityData>()
                .AsSingle();
        }
    }
}