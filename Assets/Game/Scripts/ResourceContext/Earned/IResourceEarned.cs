using System.Collections.Generic;
using Game.Scripts.ResourceContext.Type;

namespace Game.Scripts.ResourceContext.Earned
{
    public interface IResourceEarned
    {
        public IReadOnlyDictionary<ResourceType, int> Resources { get; }
    }
}