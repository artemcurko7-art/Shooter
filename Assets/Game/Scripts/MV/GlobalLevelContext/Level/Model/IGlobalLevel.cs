using System;

namespace Game.Scripts.MV.GlobalLevelContext.Level.Model
{
    public interface IGlobalLevel
    {
        public event Action<int> ValueChanged;
        public void Update();
    }
}