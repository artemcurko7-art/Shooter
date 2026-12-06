using Game.Scripts.CardContext;
using Game.Scripts.CardContext.Type;
using UnityEngine;

namespace Game.Scripts.Configs.CardContext
{
    public abstract class CardConfig : ScriptableObject
    {
        [field: SerializeField] public CardType Type { get; private set; }
        [field: SerializeField] public string Title { get; private set; }
        [field: SerializeField] public string Description { get; private set; }
        [field: SerializeField] public Sprite Icon { get; private set; }
    }
}