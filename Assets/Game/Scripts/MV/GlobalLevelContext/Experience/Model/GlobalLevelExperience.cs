using System;
using UnityEngine;

namespace Game.Scripts.MV.GlobalLevelContext.Experience.Model
{
    public class GlobalLevelExperience : IGlobalLevelExperience, IGlobalLevelExperienceUpped
    {
        private int _value;
        private int _maxValue;

        public event Action<int, int> ValueChanged;
        public event Action Upped;

        public GlobalLevelExperience()
        {
            _maxValue = 300;
        }
        
        public int Value
        {
            get => _value;

            private set
            {
                _value = Mathf.Clamp(value, 0, int.MaxValue);
                ValueChanged?.Invoke(_value, _maxValue);
            }
        }

        // public void Update()
        // {
        //     ValueChanged?.Invoke(_value);
        // }

        public void Add(int amount)
        {
            Value += amount;

            while (Value >= _maxValue)
                UpLevel();
        }

        private void UpLevel()
        {
            var calculation = Value - _maxValue;
            Value = 0;
            Value += calculation;
            _maxValue *= 2;
            Upped?.Invoke();
        }
    }
}