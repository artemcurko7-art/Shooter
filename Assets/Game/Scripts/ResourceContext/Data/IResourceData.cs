using System.Collections.Generic;
using Game.Scripts.ResourceContext;
using Game.Scripts.ResourceContext.Type;

namespace Game.Scripts.Service.ResourceContext
{
    public interface IResourceData
    {
        public IReadOnlyDictionary<ResourceType, Resource> Resources { get; }
    }
}