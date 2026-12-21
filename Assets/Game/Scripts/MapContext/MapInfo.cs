using System;
using UnityEngine;

namespace Game.Scripts.MapContext
{
    [Serializable]
    public class MapInfo
    {
        [field: SerializeField] public Map[] Maps { get; private set; }
        [field: SerializeField] public Sprite Icon { get; private set; }
        [field: SerializeField] public int Difficulty { get; private set; }
        [field: SerializeField] public bool HasBoss { get; private set; }
    }
}