using System;
using UnityEngine;

namespace Game.Scripts.GameCoreContext.Ended.Display
{
    [Serializable]
    public class DisplayBackgroundContextGameEnded
    {
        [field: SerializeField] public Sprite Victory { get; private set; }
        [field: SerializeField] public Sprite Defeat { get; private set; }
    }
}