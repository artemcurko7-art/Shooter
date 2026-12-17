using Game.Scripts.MV.StatContext.Type;
using UnityEngine;

namespace Game.Scripts.UI.Genetic
{
    [CreateAssetMenu(
        fileName = "StatData",
        menuName = "Game/Genetic/Stat Data")]
    public class StatData : ScriptableObject
    {
        [SerializeField] private StatType _type;
        [SerializeField] private int _id;
        [SerializeField] private Sprite _icon;
        [SerializeField] private float _startValue;
        [SerializeField] private float _increaseValue = 0.5f;

    }
}