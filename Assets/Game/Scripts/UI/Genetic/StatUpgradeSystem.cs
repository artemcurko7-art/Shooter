using System.Reflection;
using Game.Scripts.MV.StatContext;
using Game.Scripts.MV.StatContext.Type;
using UnityEngine;
using YG;

namespace Game.Scripts.UI.Genetic
{
    public class StatUpgradeSystem : MonoBehaviour
    {
        [SerializeField] private StatsDatabase _statsDatabase;
        [SerializeField] private AdditionSystem _additionSystem;

        public float IncreaseNumber => _statsDatabase && _statsDatabase.Count > 0
                ? _statsDatabase.GetStatAt(0).increaseValue
                : 0f;

        public float GetStatValue(StatType type)
        {
            var stat = _statsDatabase.GetStat(type);

            if (stat == null)
                return 0f;

            if (!TryGetSaveField(stat, out var field))
                return 0f;

            return (float)field.GetValue(YG2.saves);
        }

        public bool TryIncrease(StatType type, int index)
        {
            if (!GeneticSystem.IsAvailableStat(index))
                return false;

            var stat = _statsDatabase.GetStat(type);

            if (stat == null)
            {
                Debug.LogWarning(
                    $"[StatUpgradeSystem] Не найдена характеристика: {type}",
                    this);

                return false;
            }

            if (!TryGetSaveField(stat, out var field))
                return false;

            var currentValue = (float)field.GetValue(YG2.saves);

            field.SetValue(
                YG2.saves,
                currentValue + stat.increaseValue);

            YG2.saves.IdSavedStatCount++;

            _additionSystem?.OnStatUpgraded();

            YG2.SaveProgress();

            return true;
        }

        private bool TryGetSaveField(
            StatsDatabase.StatInfo stat,
            out FieldInfo field)
        {
            field = null;

            if (string.IsNullOrEmpty(stat.saveFieldName))
            {
                Debug.LogError(
                    $"[StatUpgradeSystem] Не указано поле сохранения для {stat.type}!",
                    this);

                return false;
            }

            field = typeof(SavesYG).GetField(
                stat.saveFieldName,
                BindingFlags.Public | BindingFlags.Instance);

            if (field != null && field.FieldType == typeof(float)) return true;
            Debug.LogError($"[StatUpgradeSystem] Поле '{stat.saveFieldName}' " 
                           + $"не найдено или не является float!",
                this);

            field = null;
            return false;

        }
    }
}