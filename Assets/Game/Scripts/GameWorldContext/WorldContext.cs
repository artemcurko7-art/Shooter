using System;
using System.Linq;
using Game.Scripts.GameCoreContext.Ended.Display;
using Game.Scripts.GameWorldContext.Type;
using Game.Scripts.MapContext;
using Game.Scripts.ResourceContext;
using Game.Scripts.Wave;
using UnityEngine;

namespace Game.Scripts.GameWorldContext
{
    [Serializable]
    public class WorldContext
    {
        [field: Header("Common")]
        [field: SerializeField] public GameWorldType Type { get; private set; }
        [field: SerializeField] public string Name { get; private set; }
        
        [field: Header("Map")]
        [field: SerializeField] public MapInfo Map { get; private set; }
        
        [field: Header("Wave")]
        [field: SerializeField] public WaveEntry[] Waves { get; private set; }
        
        [field: Header("Result Background")]
        [field: SerializeField] public DisplayBackgroundContextGameEnded DisplayBackgroundContext { get; private set; }
        
        [field: Header("Resource")]
        [field: SerializeField] public ResourceInfo[] Resources { get; private set; }
    }
}