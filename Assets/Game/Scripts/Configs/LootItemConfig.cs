using Game.Scripts.Equipment.EquipmentContext.Type;
using Game.Scripts.LootItemContext;
using NaughtyAttributes;
using UnityEngine;

namespace Game.Scripts.Configs
{
    [CreateAssetMenu(menuName = "Source/Config/LootItem", fileName = "LootItem", order = 13)]
    public class LootItemConfig : ScriptableObject
    {
        private const int DefaultValue = 20;
        
        [field: SerializeField] public RarityType RarityType { get; private set; }
        [field: SerializeField] public LootItem View { get; private set; }
        [field: AllowNesting]
        [field: SerializeField, ReadOnly] public int Value { get; private set; }

        private void OnValidate()
        {
            Value = DefaultValue;
        }
    }
}