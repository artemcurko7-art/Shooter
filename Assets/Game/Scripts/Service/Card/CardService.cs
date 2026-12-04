using System.Collections.Generic;
using Game.Scripts.CardContext;
using Game.Scripts.CardContext.Data;
using Game.Scripts.CardContext.Type;
using Game.Scripts.Factory;
using Game.Scripts.MV.GameplayLevelContext.Model;
using Game.Scripts.PlayerContext;
using Game.Scripts.Service.Subscriber;
using UnityEngine;

namespace Game.Scripts.Service.Card
{
    public class CardService : ISubscriber
    {
        private const int MaxCards = 3;
        
        private readonly ICardData _data;
        private readonly CardViewFactory _factory;
        private readonly ProjectileCardFactory _projectileCardFactory;
        private readonly IGameplayLevelUpped _gameplayLevelUpped;
        private readonly List<CardView> _views = new();
        private readonly Transform _container;
        private int _pendingUps;
        private bool _isShowingCards;
        
        public CardService(
            ICardData data, 
            CardViewFactory factory,
            ProjectileCardFactory projectileCardFactory,
            IGameplayLevelUpped gameplayLevelUpped,
            Transform container)
        {
            _data = data;
            _factory = factory;
            _projectileCardFactory = projectileCardFactory;
            _gameplayLevelUpped = gameplayLevelUpped;
            _container = container;
        }

        public void Subscribe()
        {
            _gameplayLevelUpped.Upped += OnUpped;
        }

        public void Unsubscribe()
        {
            _gameplayLevelUpped.Upped -= OnUpped;
        }

        public void Select(CardType type)
        {
            Clear();

            if (_pendingUps > 0)
                ShowCards();
            
            _projectileCardFactory.Create(_data.Cards[type].TrajectoryType, _data.Cards[type].Projectile);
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
        }

        private void ShowCards()
        {
            _pendingUps--;
            _isShowingCards = true;
            
            for (int i = 0; i < MaxCards; i++)
            {
                var view = _factory.Create(_data.Cards[CardType.Boomerang], _container, i);
                _views.Add(view);
            }
        }
    }
}