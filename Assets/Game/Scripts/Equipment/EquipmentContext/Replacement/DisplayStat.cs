using System;
using System.Collections.Generic;
using Game.Scripts.MV.StatContext.Type;
using Game.Scripts.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.Equipment.EquipmentContext.Replacement
{
    public class DisplayStat : MonoBehaviour
    {
        [SerializeField] private Image _icon;
        [SerializeField] private GameObject _upArrow;
        [SerializeField] private GameObject _downArrow;
        [SerializeField] private TMP_Text _nameText;
        [SerializeField] private TMP_Text _valueText;

        [Header("Стрелки")]
        [SerializeField] private List<Image> _upArrows;
        [SerializeField] private List<Image> _downArrows;

        public void Initialize(StatType type, Sprite icon, string name, int value, bool isPercentageValue)
        {
            Type = type;
            Value = value;
            IsPercentageValue = isPercentageValue;
            _icon.sprite = icon;
            _nameText.text = name;
            _valueText.text = isPercentageValue ? $"{value}%" : value.ToString();
        }

        public StatType Type { get; private set; }
        public int Value { get; private set; }
        public bool IsPercentageValue { get; private set; }

        private void Awake()
        {
            FillArrows();
        }

        private void FillArrows()
        {
            foreach (var image in _upArrows)
            {
                image.color = StatusColors.GetColor(true);
            }
            
            foreach (var image in _downArrows)
            {
                image.color = StatusColors.GetColor(false);
            }
        }

        public void SetArrowDirection(bool isUp)
        {
            _upArrow.SetActive(isUp);
            _downArrow.SetActive(!isUp);
        }

        public void SetArrowNeutral()
        {
            _upArrow.SetActive(false);
            _downArrow.SetActive(false);
        }

        public void OnDestroyed()
        {
            Destroy(gameObject);
        }
    }
}