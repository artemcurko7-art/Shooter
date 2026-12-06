using System.Collections.Generic;

namespace Game.Scripts.Equipment.CharacterContext.Resolver
{
    public interface ICharacterStatResolver
    {
        public IReadOnlyList<Character> Characters { get; }
    }
}