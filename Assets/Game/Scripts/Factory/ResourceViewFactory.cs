using Game.Scripts.Configs;
using Game.Scripts.ResourceContext;
using UnityEngine;
using Zenject;

namespace Game.Scripts.Factory
{
    public class ResourceViewFactory
    {
        private readonly ResourceView _view;
        private readonly DiContainer _container;
        
        public ResourceViewFactory(ResourceView view, DiContainer container)
        {
            _view = view;
            _container = container;
        }
        
        public ResourceView Create(ResourceViewConfig config, Transform container, int value)
        {
            var view = _container.InstantiatePrefabForComponent<ResourceView>(_view, Vector3.zero, Quaternion.identity, container);
            view.Initialize(config.Icon, value, config.Width, config.Height);

            return view;
        }
    }
}