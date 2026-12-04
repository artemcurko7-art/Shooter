using System;

namespace Game.Scripts.MV.GameplayLevelContext.Model
{
    public interface IGameplayLevel
    {
        public int MaxValue { get; }
        public event Action<int> ValueChanged;
    }
}