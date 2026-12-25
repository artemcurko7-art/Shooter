using System;
using Game.Scripts.MV.GlobalLevelContext.Experience.Model;
using Game.Scripts.Service.Subscriber;
using UnityEngine;

namespace Game.Scripts.MV.GlobalLevelContext.Level.Model
{
    public class GlobalLevel : IGlobalLevel, ISubscriber
    {
        private readonly IGlobalLevelExperienceUpped _upped;
        private int _value;

        public event Action<int> ValueChanged;

        public GlobalLevel(IGlobalLevelExperienceUpped upped)
        {
            _upped = upped;

            Value = 1;
        }
        
        public int Value
        {
            get => _value;

            private set
            {
                _value = Math.Clamp(value, 1, int.MaxValue);
                ValueChanged?.Invoke(_value);
            }
        }

        public void Subscribe()
        {
            _upped.Upped += OnUpped;
        }

        public void Unsubscribe()
        {
            _upped.Upped -= OnUpped;
        }

        public void Update()
        {
            ValueChanged?.Invoke(Value);
        }

        private void OnUpped()
        {
            Value++;
        }
    }
}