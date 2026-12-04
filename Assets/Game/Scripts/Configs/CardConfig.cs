using Game.Scripts.CardContext;
using Game.Scripts.CardContext.Type;
using NaughtyAttributes;
using UnityEngine;

namespace Game.Scripts.Configs
{
    [CreateAssetMenu(menuName = "Source/Config/Card", fileName = "Card", order = 12)]
    public class CardConfig : ScriptableObject
    {
        [field: SerializeField] public CardType Type { get; private set; }
        [field: SerializeField] public TrajectoryType TrajectoryType { get; private set; }
        [field: SerializeField] public ProjectileCard Projectile { get; private set; }
        [field: SerializeField] public string Name { get; private set; }
        [field: SerializeField] public Sprite Icon { get; private set; }
        [field: SerializeField] public string Description { get; private set; }
    }
}