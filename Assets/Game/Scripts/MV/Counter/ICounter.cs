using System;

namespace Game.Scripts.MV.Counter
{
    public interface ICounter
    {
        public event Action<int> ValueChanged;
    }
}