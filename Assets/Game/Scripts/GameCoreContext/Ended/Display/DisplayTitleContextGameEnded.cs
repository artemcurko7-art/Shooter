using System;
using UnityEngine;

namespace Game.Scripts.GameCoreContext.Ended.Display
{
    [Serializable]
    public class DisplayTitleContextGameEnded
    {
        [field: Header("Victory")]
        [field: SerializeField] public Sprite VictoryRussian { get; private set; }
        [field: SerializeField] public Sprite VictoryEnglish { get; private set; }
        [field: SerializeField] public Sprite VictoryTurkey { get; private set; }
        
        [field: Header("Defeat")]
        [field: SerializeField] public Sprite DefeatRussian { get; private set; }
        [field: SerializeField] public Sprite DefeatEnglish { get; private set; }
        [field: SerializeField] public Sprite DefeatTurkey { get; private set; }
    }
}