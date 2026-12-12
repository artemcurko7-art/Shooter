using System;

namespace Game.Scripts.ResourceContext
{
    public interface IRuby
    {
        public event Action<int> ValueChanged;
    }
}