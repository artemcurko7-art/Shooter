using System.Collections.Generic;
using Game.Scripts.Configs;
using Game.Scripts.ResourceContext.Type;

namespace Game.Scripts.Service.ResourceContext
{
    public interface IResourceViewData
    {
        public IReadOnlyDictionary<ResourceType, ResourceViewConfig> Views { get; }
    }
}