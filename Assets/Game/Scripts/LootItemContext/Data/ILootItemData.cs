using System.Collections.Generic;
using Game.Scripts.Configs;
using Game.Scripts.Equipment.EquipmentContext.Type;

namespace Game.Scripts.LootItemContext.Data
{
    public interface ILootItemData
    {
        public IReadOnlyDictionary<RarityType, LootItemConfig> LootItems { get; }
    }
}