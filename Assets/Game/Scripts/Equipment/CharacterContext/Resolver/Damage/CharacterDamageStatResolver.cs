using Game.Scripts.MV.StatContext;
using Game.Scripts.MV.StatContext.Type;

namespace Game.Scripts.Equipment.CharacterContext.Resolver.Damage
{
    public class CharacterDamageStatResolver : ICharacterDamageStatResolver
    {
        private readonly ICharacterStatResolver _resolver;
        private int _damageValue;
        
        public CharacterDamageStatResolver(ICharacterStatResolver resolver)
        {
            _resolver = resolver;
            
            Resolve();
        }

        public DamageStat Damage { get; private set; }

        private void Resolve()
        {
            foreach (var character in _resolver.Characters)
                _damageValue += character.Stats[StatType.Damage].Value;
            
            Damage = new DamageStat(_damageValue, false);
        }
    }
}