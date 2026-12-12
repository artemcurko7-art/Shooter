using System;
using Game.Scripts.Common.Interfaces;
using Game.Scripts.Configs;
using Game.Scripts.LootItemContext;
using Game.Scripts.PassiveAbilityContext.Data;
using Game.Scripts.PoolMono;
using Game.Scripts.ProjectileContext;
using Game.Scripts.ResourceContext;
using Game.Scripts.UnitContext.Creator;
using Game.Scripts.VFX;
using Game.Scripts.WeaponContext.Shooting;
using UnityEngine;
using Zenject;

namespace Game.Scripts.Static.Extensions
{
    public static class DiContainerExtensions
    {
        public static PassiveAbilityViewPool InstantiatePassiveAbilityViewPool(this DiContainer container, PassiveAbilityData data, Transform transform)
        {
            return container.Instantiate<PassiveAbilityViewPool>(new object[] { data, transform });
        }
        
        public static UnitPool InstantiateUnitPool(this DiContainer container, UnitConfig config)
        {
            return container.Instantiate<UnitPool>(new object[] { config });
        }
        
        public static ProjectilePool InstantiateProjectilePool(this DiContainer container, Projectile projectile)
        {
            return container.Instantiate<ProjectilePool>(new object[] { projectile });
        }
        
        public static EffectPool InstantiateEffectPool(this DiContainer container, Effect effect)
        {
            return container.Instantiate<EffectPool>(new object[] { effect });
        }
        
        public static LootItemPool InstantiateLootItemPool(this DiContainer container, LootItemConfig config)
        {
            return container.Instantiate<LootItemPool>(new object[] { config });
        }
        
        public static IWeaponShooting InstantiateWeaponShooting(this DiContainer container, Type type, IWeaponShootingConfig config, ProjectilePool projectilePool)
        {
            return (IWeaponShooting)container.Instantiate(type,new object[] { config, projectilePool });
        }
        
        public static IAttackerCreator InstantiateThrowerAttackerCreator(this DiContainer container, Type type, UnitConfig config, IAttacker attacker)
        {
            return (IAttackerCreator)container.Instantiate(type,new object[] { config, attacker });
        }
        
        public static IAttackerCreator InstantiateAttackerCreator(this DiContainer container, Type type, UnitConfig config)
        {
            return (IAttackerCreator)container.Instantiate(type,new object[] { config });
        }
        
        public static Energy InstantiateEnergy(this DiContainer container, Type type, int maxValue)
        {
            return (Energy)container.Instantiate(type,new object[] { maxValue });
        }
    }
}