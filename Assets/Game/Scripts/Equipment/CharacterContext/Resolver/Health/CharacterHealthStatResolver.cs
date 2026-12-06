using Game.Scripts.MV.StatContext;
using Game.Scripts.MV.StatContext.Type;

namespace Game.Scripts.Equipment.CharacterContext.Resolver.Health
{
    public class CharacterHealthStatResolver : ICharacterHealthStatResolver
    {
        private readonly ICharacterStatResolver _resolver;
        private int _healthValue;
        
        public CharacterHealthStatResolver(ICharacterStatResolver resolver)
        {
            _resolver = resolver;
            
            Resolve();
        }

        public HealthStat Health { get; private set; }

        private void Resolve()
        {
            foreach (var character in _resolver.Characters)
                _healthValue += character.Stats[StatType.Health].Value;
            
            Health = new HealthStat(_healthValue, false);
        }
    }
}