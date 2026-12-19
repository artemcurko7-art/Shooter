using System;
using Game.Scripts.ResourceContext;
using UnityEngine;

namespace Game.Scripts.MV.GlobalLevelContext
{
    [Serializable]
    public class GlobalLevelInfo
    {
        [field: SerializeField] public ResourceInfo[] Resources { get; private set; }
    }
}