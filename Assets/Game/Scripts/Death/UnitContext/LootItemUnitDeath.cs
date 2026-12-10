using Game.Scripts.Common.Classes.Rarity;
using Game.Scripts.Equipment.EquipmentContext.Type;
using Game.Scripts.LootItemContext.Data;
using Game.Scripts.PoolMono.Repository.LootItem;
using Game.Scripts.Service.UnitContext;
using Game.Scripts.Static.UserUtils;
using Game.Scripts.UnitContext;
using UnityEngine;

namespace Game.Scripts.Death.UnitContext
{
    public class LootItemUnitDeath : UnitDeathObserver
    {
        private readonly ILootItemPoolRepository _poolRepository;
        private readonly IRarityData _rarityData;
        
        public LootItemUnitDeath(ILootItemPoolRepository poolRepository, IRarityData rarityData, IUnitService unitService) 
            : base(unitService)
        {
            _poolRepository = poolRepository;
            _rarityData = rarityData;
        }

        protected override void OnDead(Unit unit)
        {
            for (int i = 0; i < 2; i++)
            {
                RarityType rarityType = WeightedRandomSampling.GetRandomWeighted<RarityType>();
                var view = _poolRepository.Pools[rarityType].Get();
                view.Initialize(unit.Transform.position);
                //view.Initialize(view.Value * _rarityData.Rarities[rarityType].Multiplier); Убрать комментарий
                view.Initialize(100);
            }
        }
    }
}