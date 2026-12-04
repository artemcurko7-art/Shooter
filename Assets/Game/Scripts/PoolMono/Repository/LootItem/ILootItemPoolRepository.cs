using System.Collections.Generic;
using Game.Scripts.Equipment.EquipmentContext.Type;

namespace Game.Scripts.PoolMono.Repository.LootItem
{
    public interface ILootItemPoolRepository
    {
        public IReadOnlyDictionary<RarityType, LootItemPool> Pools { get; } 
    }
}