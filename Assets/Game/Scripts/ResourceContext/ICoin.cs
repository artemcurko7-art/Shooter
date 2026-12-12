using System;

namespace Game.Scripts.ResourceContext
{
    public interface ICoin
    {
        public event Action<int> ValueChanged;
    }
}