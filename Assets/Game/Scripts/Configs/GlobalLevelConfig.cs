using Game.Scripts.MV.GlobalLevelContext;
using UnityEngine;

namespace Game.Scripts.Configs
{
    [CreateAssetMenu(menuName = "Source/Config/GlobalLevel", fileName = "GlobalLevel", order = 15)]
    public class GlobalLevelConfig : ScriptableObject
    {
        [field: SerializeField] public GlobalLevelInfo[] Levels { get; private set; }
    }
}