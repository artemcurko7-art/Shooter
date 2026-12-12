using System;
using System.Collections.Generic;
using System.Reflection;
using Game.Scripts.ResourceContext.AttributeContext;
using Game.Scripts.ResourceContext.Type;
using Game.Scripts.Static.Extensions;

namespace Game.Scripts.ResourceContext.Registry
{
    public class ResourceRegistry : IResourceRegistry
    {
        private readonly Dictionary<ResourceType, System.Type> _types = new();
        
        public ResourceRegistry()
        {
            Fill();
        }
        
        public IReadOnlyDictionary<ResourceType, System.Type> Types => _types;
        
        private void Fill()
        {
            foreach (var type in ReflectionExtensions.GetImplementations<Resource>())
            {
                var attribute = type.GetCustomAttribute<ResourceTypeAttribute>();
        
                if (attribute.Type == ResourceType.None)
                {
                    throw new InvalidOperationException(
                        $"Class '{type.Name}' cannot be assigned to ResourceType.None!");
                }
        
                if (_types.TryAdd(attribute.Type, type) == false)
                {
                    throw new InvalidOperationException(
                        $"Duplicate ResourceType registration for '{attribute.Type}'. " +
                        $"Conflict between '{_types[attribute.Type].Name}' and '{type.Name}'.");
                }
            }
        }
    }
}