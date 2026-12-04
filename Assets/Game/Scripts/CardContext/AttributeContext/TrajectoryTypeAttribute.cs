using System;
using Game.Scripts.CardContext.Type;

namespace Game.Scripts.CardContext.AttributeContext
{
    [AttributeUsage(AttributeTargets.Class, Inherited = false)]
    public class TrajectoryTypeAttribute : Attribute
    {
        public TrajectoryTypeAttribute(TrajectoryType type)
        {
            Type = type;
        }
        
        public TrajectoryType Type { get; }
    }
}