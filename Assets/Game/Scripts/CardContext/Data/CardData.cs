using System;
using System.Collections.Generic;
using Game.Scripts.CardContext.Type;
using Game.Scripts.Configs.CardContext;
using UnityEngine;

namespace Game.Scripts.CardContext.Data
{
    public class CardData : ICardData
    {
        private readonly CardConfig[] _configs;
        private readonly Dictionary<CardType, CardConfig> _cards = new();

        public CardData()
        {
            _configs = Resources.LoadAll<CardConfig>("Configs/Card");
            
            Fill();
        }

        public IReadOnlyDictionary<CardType, CardConfig> Cards => _cards;

        private void Fill()
        {
            foreach (var config in _configs)
            {
                if (config.Type == CardType.None)
                    throw new InvalidOperationException($"Not type: {config.Type}");

                if (_cards.ContainsKey(config.Type))
                    throw new InvalidOperationException($"Duplicate type: {config.Type}");

                _cards.Add(config.Type, config);
            }
        }
    }
}