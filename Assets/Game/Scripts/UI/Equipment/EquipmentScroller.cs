using System.Collections.Generic;
using Game.Scripts.UI.Animation;
using UnityEngine;

namespace Game.Scripts.UI.Equipment
{
    public class EquipmentScroller : MonoBehaviour
    {
        [SerializeField] private CategoryMenuScroller _scroller;
        [SerializeField] private List<Transform> _items;
    }
}