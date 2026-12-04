using System;
using System.Collections.Generic;
using Game.Scripts.Configs;
using Game.Scripts.Equipment.EquipmentContext.Type;
using UnityEngine;

namespace Game.Scripts.LootItemContext.Data
{
    public class LootItemData : ILootItemData
    {
        private readonly LootItemConfig[] _configs;
        private readonly Dictionary<RarityType, LootItemConfig> _lootItems = new();

        public LootItemData()
        {
            _configs = Resources.LoadAll<LootItemConfig>("Configs/LootItem");

            Fill();
        }

        public IReadOnlyDictionary<RarityType, LootItemConfig> LootItems => _lootItems;

        private void Fill()
        {
            foreach (var config in _configs)
            {
                if (config.RarityType == RarityType.None)
                    throw new InvalidOperationException($"Not type: {config.RarityType}");

                if (_lootItems.ContainsKey(config.RarityType))
                    throw new InvalidOperationException($"Duplicate type: {config.RarityType}");

                _lootItems.Add(config.RarityType, config);
            }
        }
    }
}