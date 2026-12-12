using System;
using Game.Scripts.ResourceContext.Type;

namespace Game.Scripts.ResourceContext.AttributeContext
{
    [AttributeUsage(AttributeTargets.Class, Inherited = false)]
    public class ResourceTypeAttribute : Attribute
    {
        public ResourceTypeAttribute(ResourceType type)
        {
            Type = type;
        }
        
        public ResourceType Type { get; }
    }
}