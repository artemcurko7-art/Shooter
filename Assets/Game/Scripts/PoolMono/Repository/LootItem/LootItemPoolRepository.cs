using System.Collections.Generic;
using Game.Scripts.Common.Classes.Rarity;
using Game.Scripts.Equipment.EquipmentContext.Type;
using Game.Scripts.LootItemContext.Data;
using Game.Scripts.Static.Extensions;
using UnityEngine;
using Zenject;

namespace Game.Scripts.PoolMono.Repository.LootItem
{
    public class LootItemPoolRepository : ILootItemPoolRepository
    {
        private readonly Dictionary<RarityType, LootItemPool> _pools = new();
        
        public LootItemPoolRepository(ILootItemData data, DiContainer container)
        {
            foreach (var lootItem in data.LootItems)
            {
                var pool = container.InstantiateLootItemPool(lootItem.Value);
                _pools.Add(lootItem.Key, pool);
            }
        }
        
        public IReadOnlyDictionary<RarityType, LootItemPool> Pools => _pools;
    }
}