using System;
using Game.Scripts.Common.Classes;
using UnityEngine;

namespace Game.Scripts.LootItemContext
{
    public class LootItem : PhysicalBody<LootItem>
    {
        public event Action<LootItem> Released;
        
        public int Value { get; private set; }
        
        public void Initialize(int value)
        {
            Value = value;
        }

        public void OnReleased()
        {
            Released?.Invoke(this);
        }
    }
}