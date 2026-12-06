using Game.Scripts.CardContext;
using Game.Scripts.Configs;
using Game.Scripts.Configs.CardContext;
using UnityEngine;
using Zenject;

namespace Game.Scripts.Factory
{
    public class CardViewFactory
    {
        private readonly CardView _view;
        private readonly DiContainer _container;
        
        public CardViewFactory(CardView view, DiContainer container)
        {
            _view = view;
            _container = container;
        }

        public CardView Create(CardConfig config, Transform container, int level)
        {
            var view = _container.InstantiatePrefabForComponent<CardView>(_view, Vector3.zero, Quaternion.identity, container);
            view.Initialize(config, config.Title, config.Icon, config.Description, level);
            
            return view;
        }
    }
}