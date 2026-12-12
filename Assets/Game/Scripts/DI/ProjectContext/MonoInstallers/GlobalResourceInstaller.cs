using Game.Scripts.Factory;
using Game.Scripts.ResourceContext.Registry;
using Game.Scripts.Service.ResourceContext;
using Zenject;

namespace Game.Scripts.DI.ProjectContext.MonoInstallers
{
    public class GlobalResourceInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container
                .Bind<IResourceRegistry>()
                .To<ResourceRegistry>()
                .AsSingle();

            Container
                .Bind<IResourceData>()
                .To<ResourceData>()
                .AsSingle();

            Container
                .Bind<IResourceViewData>()
                .To<ResourceViewData>()
                .AsSingle();
            
            Container
                .Bind<ResourceFactory>()
                .AsSingle();
        }
    }
}