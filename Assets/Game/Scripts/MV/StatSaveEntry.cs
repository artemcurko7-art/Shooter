using System;
using Game.Scripts.MV.StatContext.Type;

namespace Game.Scripts.UI.Genetic
{
    [Serializable]
    public class StatSaveEntry
    {
        public StatType type;
        public float value;

        public StatSaveEntry(StatType type, float value)
        {
            this.type = type;
            this.value = value;
        }
    }
}