using System;

namespace Game.Scripts.MV.GameProgressContext
{
    public interface ILevelCompletion
    {
        public event Action LevelCompleted;
    }
}