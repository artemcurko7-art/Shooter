using Game.Scripts.Configs;
using Game.Scripts.Factory;
using Game.Scripts.LootItemContext;
using UnityEngine.Pool;
using Zenject;

namespace Game.Scripts.PoolMono
{
    public class LootItemPool : PoolMono<LootItem>
    {
        private readonly LootItemConfig _config;
        private readonly LootItemFactory _factory;
        
        public LootItemPool(LootItemConfig config, LootItemFactory factory, DiContainer container) : base(container)
        {
            _config = config;
            _factory = factory;
            
            SetPrefab(config.View);
        }
        
        protected override void ActionOnGet(LootItem lootItem)
        {
            base.ActionOnGet(lootItem);
            lootItem.Released += OnRelease;
        }

        protected override void ActionOnRelease(LootItem lootItem)
        {
            base.ActionOnRelease(lootItem);
            lootItem.ResetSettings();
        }

        protected override void OnRelease(LootItem lootItem)
        {
            base.OnRelease(lootItem);
            lootItem.Released -= OnRelease;
        }
        
        protected override ObjectPool<LootItem> Create()
        {
            return new ObjectPool<LootItem>(
                createFunc: () => 
                    _factory.Create(_config),
                actionOnGet: (prefab) => ActionOnGet(prefab),
                actionOnRelease: (prefab) => ActionOnRelease(prefab));
        }
    }
}