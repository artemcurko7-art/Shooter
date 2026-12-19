using System;

namespace Game.Scripts.MV.GlobalLevelContext.Experience.View
{
    public interface ILevelUpAnimationSource
    {
        public event Action LevelUpAnimationCompleted;
    }
}