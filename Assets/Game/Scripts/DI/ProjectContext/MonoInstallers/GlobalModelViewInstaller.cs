using Game.Scripts.MV.GlobalLevelContext.Data;
using Game.Scripts.MV.GlobalLevelContext.Experience.Model;
using Game.Scripts.MV.GlobalLevelContext.Level.Model;
using Zenject;

namespace Game.Scripts.DI.ProjectContext.MonoInstallers
{
    public class GlobalModelViewInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            BindGlobalLevel();
        }

        private void BindGlobalLevel()
        {
            Container
                .Bind<IGlobalLevelData>()
                .To<GlobalLevelData>()
                .AsSingle()
                .NonLazy();

            Container
                .BindInterfacesTo<GlobalLevel>()
                .AsSingle();
            
            Container
                .BindInterfacesAndSelfTo<GlobalLevelExperience>()
                .AsSingle();
        }
    }
}