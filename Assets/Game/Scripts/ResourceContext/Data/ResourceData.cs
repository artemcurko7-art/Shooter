using System.Collections.Generic;
using Game.Scripts.Factory;
using Game.Scripts.ResourceContext;
using Game.Scripts.ResourceContext.Registry;
using Game.Scripts.ResourceContext.Type;
using UnityEngine;

namespace Game.Scripts.Service.ResourceContext
{
    public class ResourceData : IResourceData
    {
        private readonly IResourceRegistry _registry;
        private readonly ResourceFactory _factory;
        private readonly Dictionary<ResourceType, Resource> _resources = new();
        
        public ResourceData(IResourceRegistry registry, ResourceFactory factory)
        {
            _registry = registry;
            _factory = factory;
            
            Fill();
        }

        public IReadOnlyDictionary<ResourceType, Resource> Resources => _resources;

        private void Fill()
        {
            foreach (var type in _registry.Types)
            {
                var resource = _factory.Create(type.Value);
                _resources.Add(type.Key, resource);
            }
        }
    }
}