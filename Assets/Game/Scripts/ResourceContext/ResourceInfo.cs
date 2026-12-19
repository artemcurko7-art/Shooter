using System;
using Game.Scripts.ResourceContext.Type;
using UnityEngine;

namespace Game.Scripts.ResourceContext
{
    [Serializable]
    public class ResourceInfo
    {
        [field: SerializeField] public ResourceType Type { get; private set; }
        [field: SerializeField] public int Value { get; private set; }
    }
}