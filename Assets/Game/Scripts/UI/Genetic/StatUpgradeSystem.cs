
using System.Reflection;
using Game.Scripts.MV.StatContext;
using Game.Scripts.MV.StatContext.Type;
using UnityEngine;
using YG;

namespace Game.Scripts.UI.Genetic
{
    public class StatUpgradeSystem : MonoBehaviour
    {
        public const int MaxUpgradeCount = 100;

        [SerializeField] private StatsDatabase _statsDatabase;
        [SerializeField] private AdditionSystem _additionSystem;

        public float IncreaseNumber =>
            _statsDatabase && _statsDatabase.Count > 0
                ? _statsDatabase.GetStatAt(0).increaseValue
                : 0f;

        /// <summary>
        /// Возвращает количество прокачек конкретной характеристики.
        /// </summary>
        public int GetUpgradeCount(StatType type)
        {
            if (!_statsDatabase || _statsDatabase.Count == 0)
                return 0;

            int totalUpgrades = Mathf.Max(0, YG2.saves.IdSavedStatCount);

            int databaseCount = _statsDatabase.Count;

            // Количество полных циклов по базе характеристик.
            int fullCycles = totalUpgrades / databaseCount;

            // Количество элементов в незавершённом цикле.
            int remainder = totalUpgrades % databaseCount;

            int upgradeCount = 0;

            for (int i = 0; i < databaseCount; i++)
            {
                var stat = _statsDatabase.GetStatAt(i);

                if (stat == null || stat.type != type)
                    continue;

                upgradeCount += fullCycles;

                // Учитываем оставшуюся часть цикла.
                if (i < remainder)
                    upgradeCount++;
            }

            return upgradeCount;
        }

        public bool IsUpgradeLimitReached(StatType type)
        {
            return GetUpgradeCount(type) >= MaxUpgradeCount;
        }

        public float GetStatValue(StatType type)
        {
            if (!_statsDatabase)
                return 0f;

            var stat = _statsDatabase.GetStat(type);

            if (stat == null)
                return 0f;

            if (!TryGetSaveField(stat, out var field))
                return 0f;

            return (float)field.GetValue(YG2.saves);
        }

        public bool TryIncrease(StatType type, int index)
        {
            if (!_statsDatabase)
                return false;

            if (!GeneticSystem.IsAvailableStat(index))
                return false;

            // Проверяем, соответствует ли тип характеристики текущей ячейке.
            var indexedStat = _statsDatabase.GetStatAt(index);

            if (indexedStat == null || indexedStat.type != type)
            {
                Debug.LogWarning(
                    $"[StatUpgradeSystem] Тип {type} не соответствует ячейке {index}.",
                    this);

                return false;
            }

            // Проверяем индивидуальный лимит прокачек.
            int currentUpgradeCount = GetUpgradeCount(type);

            if (currentUpgradeCount >= MaxUpgradeCount)
            {
                Debug.Log(
                    $"[StatUpgradeSystem] Характеристика {type} достигла " +
                    $"максимального уровня прокачки ({MaxUpgradeCount}).",
                    this);

                return false;
            }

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

            if (field != null && field.FieldType == typeof(float))
                return true;

            Debug.LogError(
                $"[StatUpgradeSystem] Поле '{stat.saveFieldName}' " +
                "не найдено или не является float!",
                this);

            field = null;
            return false;
        }
    }
}
