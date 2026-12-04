using System.Collections.Generic;
using Game.Scripts.CardContext.Type;

namespace Game.Scripts.CardContext.Registry
{
    public interface ITrajectoryRegistry
    {
        public IReadOnlyDictionary<TrajectoryType, System.Type> Types { get; }
    }
}