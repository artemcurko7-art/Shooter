using Game.Scripts.Factory;
using Game.Scripts.ResourceContext;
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
        }
    }
}