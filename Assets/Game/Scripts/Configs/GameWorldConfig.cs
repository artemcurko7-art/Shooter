using Game.Scripts.GameCoreContext.Ended.Display;
using Game.Scripts.GameWorldContext.Type;
using Game.Scripts.MapContext;
using Game.Scripts.Wave;
using UnityEngine;

namespace Game.Scripts.Configs
{
    [CreateAssetMenu(menuName = "Source/Config/GameWorld", fileName = "GameWorld", order = 1)]
    public class GameWorldConfig : ScriptableObject
    {
        [field: SerializeField] public GameWorldType Type { get; private set; }
        [field: SerializeField] public string Name { get; private set; }
        [field: SerializeField] public Map[] Maps { get; private set; }
        [field: SerializeField] public WaveEntry[] Waves { get; private set; }
        [field: SerializeField] public DisplayBackgroundContextGameEnded DisplayBackgroundContext { get; private set; }
    }
}