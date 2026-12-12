using System.Collections.Generic;
using Game.Scripts.ResourceContext.Type;

namespace Game.Scripts.ResourceContext.Registry
{
    public interface IResourceRegistry
    {
        public IReadOnlyDictionary<ResourceType, System.Type> Types { get; }
    }
}