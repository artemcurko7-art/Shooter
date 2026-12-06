using Game.Scripts.MV.StatContext;

namespace Game.Scripts.Equipment.CharacterContext.Resolver.Damage
{
    public interface ICharacterDamageStatResolver
    {
        public DamageStat Damage { get; }
    }
}