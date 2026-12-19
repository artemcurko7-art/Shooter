using System;
using Game.Scripts.MV.StatContext;
using Game.Scripts.MV.StatContext.Type;
using Game.Scripts.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.Equipment.EquipmentContext.General
{
    public class GeneralStat : MonoBehaviour
    {
        [Header("Database")]
        [SerializeField] private StatsDatabase _statsDatabase;

        [Header("UI")]
        [SerializeField] private TMP_Text _nameText;
        [SerializeField] private TMP_Text _valueText;
        [SerializeField] private Image _icon;

        [field: SerializeField]
        public StatType Type { get; private set; }

        private void Awake()
        {
            RefreshData();
        }

        private void RefreshData()
        {
            if (!_statsDatabase)
            {
                Debug.LogError("[GeneralStat] StatsDatabase не назначена!", this);
                return;
            }

            var stat = _statsDatabase.GetStat(Type);

            if (stat == null)
            {
                Debug.LogError($"[GeneralStat] Характеристика {Type} не найдена!",this);
                return;
            }

            if (_nameText)
                _nameText.text = Localization.GetStatName(Type);

            if (_icon)
                _icon.sprite = stat.icon;
        }

        public void SetValue(int value)
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(value));

            if (_valueText)
                _valueText.text = value.ToString();
        }
    }
}