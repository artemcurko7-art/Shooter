using System.Collections.Generic;

namespace Game.Scripts.MV.GlobalLevelContext.Data
{
    public interface IGlobalLevelData
    {
        public IReadOnlyDictionary<int, GlobalLevelInfo> Levels { get; }
    }
}