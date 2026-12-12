using System;
using Game.Scripts.ResourceContext;
using Game.Scripts.Static.Extensions;
using Zenject;

namespace Game.Scripts.Factory
{
    public class ResourceFactory
    {
        private readonly DiContainer _container;
        
        public ResourceFactory(DiContainer container)
        {
            _container = container;
        }
        
        public Resource Create(Type type)
        {
            if (type == typeof(Energy))
            {
                var energy = _container.InstantiateEnergy(type, 130);
                return energy;
            }

            var obj = (Resource)_container.Instantiate(type);
            return obj;
        }
    }
}