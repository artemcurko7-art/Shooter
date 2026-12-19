using System;

namespace Game.Scripts.MV.GlobalLevelContext.Experience.Model
{
    public interface IGlobalLevelExperience
    {
        public event Action<int, int> ValueChanged;
    }
}