using Game.Scripts.GameWorldContext;
using UnityEngine;

namespace Game.Scripts.Configs
{
    [CreateAssetMenu(menuName = "Source/Config/GameWorld", fileName = "GameWorld", order = 1)]
    public class GameWorldConfig : ScriptableObject
    {
        [field: SerializeField] public WorldContext[] Contexts { get; private set; }
    }
}