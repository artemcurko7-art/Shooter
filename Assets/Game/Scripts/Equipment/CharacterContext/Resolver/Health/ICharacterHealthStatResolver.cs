using Game.Scripts.MV.StatContext;

namespace Game.Scripts.Equipment.CharacterContext.Resolver.Health
{
    public interface ICharacterHealthStatResolver
    {
        public HealthStat Health { get; }
    }
}