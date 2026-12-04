using System;

namespace Game.Scripts.MV.GameplayLevelContext.Model
{
    public interface IGameplayLevelUpped
    {
        public event Action Upped;
        public int Level { get; }
    }
}