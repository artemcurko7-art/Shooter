using System;
using System.Collections.Generic;
using System.Reflection;
using Game.Scripts.CardContext.AttributeContext;
using Game.Scripts.CardContext.Trajectory;
using Game.Scripts.CardContext.Type;
using Game.Scripts.Static.Extensions;

namespace Game.Scripts.CardContext.Registry
{
    public class TrajectoryRegistry : ITrajectoryRegistry
    {
        private readonly Dictionary<TrajectoryType, System.Type> _types = new();
        
        public TrajectoryRegistry()
        {
            Fill();
        }
        
        public IReadOnlyDictionary<TrajectoryType, System.Type> Types => _types;
        
        private void Fill()
        {
            foreach (var type in ReflectionExtensions.GetImplementations<ITrajectory>())
            {
                var attribute = type.GetCustomAttribute<TrajectoryTypeAttribute>();

                if (attribute.Type == TrajectoryType.None)
                {
                    throw new InvalidOperationException(
                        $"Class '{type.Name}' cannot be assigned to SkillType.None!");
                }

                if (_types.TryAdd(attribute.Type, type) == false)
                {
                    throw new InvalidOperationException(
                        $"Duplicate SkillType registration for '{attribute.Type}'. " +
                        $"Conflict between '{_types[attribute.Type].Name}' and '{type.Name}'.");
                }
            }
        }
    }
}