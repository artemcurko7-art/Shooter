using System.Collections.Generic;
using Game.Scripts.CardContext;
using Game.Scripts.CardContext.Data;
using Game.Scripts.CardContext.Handler;
using Game.Scripts.CardContext.Type;
using Game.Scripts.Configs.CardContext;
using Game.Scripts.Factory;
using Game.Scripts.MV.GameplayLevelContext.Model;
using Game.Scripts.Service.Subscriber;
using Game.Scripts.Static.UserUtils;
using UnityEngine;

namespace Game.Scripts.Service.Card
{
    public class CardService : ISubscriber
    {
        private const int MaxCards = 3;
        private const int MaxLevels = 5;
        
        private readonly ICardData _data;
        private readonly ICardHandler[] _handlers;
        private readonly CardViewFactory _factory;
        private readonly IGameplayLevelUpped _gameplayLevelUpped;
        private readonly List<CardView> _views = new();
        private readonly Dictionary<CardType, int> _levelValues = new();
        private readonly Transform _container;
        private int _pendingUps;
        private bool _isShowingCards;
        
        public CardService(
            ICardData data,
            ICardHandler[] handlers,
            CardViewFactory factory,
            IGameplayLevelUpped gameplayLevelUpped,
            Transform container)
        {
            _data = data;
            _handlers = handlers;
            _factory = factory;
            _gameplayLevelUpped = gameplayLevelUpped;
            _container = container;

            foreach (var card in data.Cards)
                _levelValues.Add(card.Key, 1);
        }

        public void Subscribe()
        {
            _gameplayLevelUpped.Upped += OnUpped;
        }

        public void Unsubscribe()
        {
            _gameplayLevelUpped.Upped -= OnUpped;
        }

        public void Select(CardConfig config)
        {
            Clear();

            if (_pendingUps > 0)
                ShowCards();

            foreach (var handler in _handlers)
            {
                if (handler.CanHandler(config))
                {
                    handler.Apply(config, _levelValues[config.Type]);
                    _levelValues[config.Type]++;
                    
                    return;
                }
            }
        }
        
        private void OnUpped()
        {
            _pendingUps++;

            if (_isShowingCards == false)
                ShowCards();
        }

        private void Clear()
        {
            foreach (var view in _views)
                GameObject.Destroy(view.gameObject);
            
            _views.Clear();
            _isShowingCards = false;
        }

        private void ShowCards()
        {
            _pendingUps--;
            _isShowingCards = true;
            
            List<CardType> _types = new();
                
            foreach (var card in _data.Cards)
                _types.Add(card.Key);
            
            for (int i = 0; i < MaxCards; i++)
            {
                int index = NumberGeneration.GetIntegerRandom(0, _types.Count - 1);
                var type = _types[index];
                var view = _factory.Create(_data.Cards[type], _container, _levelValues[type]);
                _views.Add(view);
            }
        }
    }
}