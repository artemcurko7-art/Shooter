using System.Collections.Generic;
using Game.Scripts.CardContext.Type;
using Game.Scripts.Configs;

namespace Game.Scripts.CardContext.Data
{
    public interface ICardData
    {
        public IReadOnlyDictionary<CardType, CardConfig> Cards { get; }
    }
}