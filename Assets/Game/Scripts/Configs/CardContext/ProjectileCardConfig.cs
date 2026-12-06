using Game.Scripts.CardContext;
using Game.Scripts.CardContext.Type;
using UnityEngine;

namespace Game.Scripts.Configs.CardContext
{
    [CreateAssetMenu(menuName = "Source/Config/Card/Projectile", fileName = "Projectile", order = 1)]
    public class ProjectileCardConfig : CardConfig
    {
        [field: SerializeField] public TrajectoryType TrajectoryType { get; private set; }
        [field: SerializeField] public ProjectileCard Projectile { get; private set; }
        [field: SerializeField] public int DamagePercent { get; private set; }
    }
}