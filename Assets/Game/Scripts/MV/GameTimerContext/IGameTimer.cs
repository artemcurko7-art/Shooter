using System;

namespace Game.Scripts.MV.GameTimerContext
{
    public interface IGameTimer
    {
        public event Action<string> OnValueChanged;
    }
}