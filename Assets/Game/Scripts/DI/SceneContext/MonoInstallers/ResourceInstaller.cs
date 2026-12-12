using Game.Scripts.Factory;
using Game.Scripts.ResourceContext;
using Game.Scripts.ResourceContext.Earned;
using UnityEngine;
using Zenject;

namespace Game.Scripts.DI.SceneContext.MonoInstallers
{
    public class ResourceInstaller : MonoInstaller
    {
        [SerializeField] private ResourceView _view;
        
        public override void InstallBindings()
        {
            Container
                .Bind<ResourceViewFactory>()
                .AsSingle()
                .WithArguments(_view);

            Container
                .BindInterfacesTo<ResourceEarned>()
                .AsSingle();
        }
    }
}