using Game.Scripts.Configs.CardContext;
using Game.Scripts.Equipment.CharacterContext.Resolver.Damage;
using Game.Scripts.Factory;
using Game.Scripts.MV.StatContext;
using UnityEngine;

namespace Game.Scripts.CardContext.Handler
{
    public class ProjectileCardHandler : ICardHandler
    {
        private const int Percent = 100;
        
        private readonly ProjectileCardFactory _factory;
        private readonly ICharacterDamageStatResolver _damageResolver;
        private ProjectileCard _view;
        
        public ProjectileCardHandler(ProjectileCardFactory factory, ICharacterDamageStatResolver damageResolver)
        {
            _factory = factory;
            _damageResolver = damageResolver;
        }
        
        public bool CanHandler(CardConfig config)
        {
            return config is ProjectileCardConfig;
        }

        public void Apply(CardConfig config, int level)
        {
            var projectileConfig = (ProjectileCardConfig)config;
            int calculationDamagePercent = projectileConfig.DamagePercent * level;
            float calculationDamage = _damageResolver.Damage.Value * calculationDamagePercent / Percent;
            int damage = Mathf.CeilToInt(calculationDamage);
            
            if (level == 1)
            {
                var damageStat = new DamageStat(damage, false);
                _view = _factory.Create(projectileConfig, damageStat);
            }
            else
            {
                _view.IncreaseDamage(-damage);
                _view.IncreaseDamage(damage);
            }
        }
    }
}