using System;

namespace Game.Scripts.ResourceContext
{
    public interface IEnergy
    {
        public event Action<int> ValueChanged;
        public int MaxValue { get; }
    }
}