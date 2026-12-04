using Game.Scripts.Configs;
using Game.Scripts.LootItemContext;
using UnityEngine;
using Zenject;

namespace Game.Scripts.Factory
{
    public class LootItemFactory
    {
        private readonly DiContainer _container;

        public LootItemFactory(DiContainer container)
        {
            _container = container;
        }

        public LootItem Create(LootItemConfig config)
        {
            var view = _container.InstantiatePrefabForComponent<LootItem>(config.View, Vector3.zero, Quaternion.identity, null);
            view.Initialize(config.Value);
            
            return view;
        }
    }
}