using UnityEngine;

namespace Game.Scripts.Configs.CardContext
{
    [CreateAssetMenu(menuName = "Source/Config/Card/Magnet", fileName = "Magnet", order = 2)]
    public class MagnetCardConfig : CardConfig
    {
        [field: SerializeField] public int Value { get; private set; }
    }
}