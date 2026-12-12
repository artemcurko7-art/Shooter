using System;

namespace Game.Scripts.ResourceContext
{
    public abstract class Resource
    {
        private int _value;
        
        public event Action<int> ValueChanged;

        public int Value
        {
            get => _value;

            private set
            {
                _value = Math.Clamp(value, 0, int.MaxValue);
                ValueChanged?.Invoke(_value);
            }
        }

        public virtual void Add(int amount)
        {
            Value += amount;
        }
    }
}