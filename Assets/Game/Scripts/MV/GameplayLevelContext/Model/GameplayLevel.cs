using System;

namespace Game.Scripts.MV.GameplayLevelContext.Model
{
    public class GameplayLevel : IGameplayLevel, IGameplayLevelUpped
    {
        private int _value;
        private int _oldValue;
        
        public event Action<int> ValueChanged;
        public event Action Upped;

        public GameplayLevel(int maxValue)
        {
            MaxValue = maxValue;
        }
        
        public int MaxValue { get; private set; }
        public int Level { get; private set; } = 1;

        public int Value
        {
            get => _value;

            private set
            {
                _value = Math.Clamp(value, 0, int.MaxValue);
                CalculateValue(_value);
                ValueChanged?.Invoke(_value);
            }
        }

        public void Add(int amount)
        {
            Value += amount;
        }

        private void CalculateValue(int value)
        {
            int calculation = value + _oldValue;

            while (calculation > MaxValue)
            {
                Value = calculation - MaxValue;
                Up();
            }
        }

        private void Up()
        {
            _oldValue = 0;
            MaxValue *= 2;
            Level++;
            _oldValue = _value;
            Upped?.Invoke();
        }
    }
}