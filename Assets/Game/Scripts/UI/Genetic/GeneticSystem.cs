
using Game.Scripts.MV.StatContext;
using Game.Scripts.MV.StatContext.Type;
using UnityEngine;
using YG;

namespace Game.Scripts.UI.Genetic
{
    public class GeneticSystem : MonoBehaviour
    {
        [Header("Компоненты")]
        [SerializeField] private StatsDatabase _statsDatabase;
        [SerializeField] private StatUpgradeSystem _statUpgradeSystem;
        [SerializeField] private AdditionSystem _additionSystem;
        [SerializeField] private GeneticScrollController _scrollController;
        [SerializeField] private GeneticPreview _geneticPreview;

        public float IncreaseNumber => _statUpgradeSystem
            ? _statUpgradeSystem.IncreaseNumber
            : 0f;

        public StatsDatabase Database => _statsDatabase;

        private bool _isInitialized;

        private void Start()
        {
            Initialize();
        }

        private void OnEnable()
        {
            if (!_isInitialized)
                return;

            RefreshUI();

            if (_scrollController)
                _scrollController.RefreshAndScroll(false);
        }

        private void Initialize()
        {
            if (_isInitialized)
                return;

            if (!_statsDatabase ||
                !_statUpgradeSystem ||
                !_additionSystem ||
                !_scrollController)
            {
                Debug.LogError(
                    "[GeneticSystem] Не назначены необходимые зависимости!",
                    this);

                return;
            }

            _scrollController.Initialize();
            _additionSystem.Initialize();

            _isInitialized = true;
        }

        public static bool IsNextStat(int statId)
        {
            return statId > YG2.saves.IdSavedStatCount;
        }

        public static bool IsAvailableStat(int statId)
        {
            return statId == YG2.saves.IdSavedStatCount;
        }

        public static bool IsAlreadyUnlocked(int statId)
        {
            return statId < YG2.saves.IdSavedStatCount;
        }

        private int GetStatUpgradeCount(StatType type)
        {
            return !_statUpgradeSystem
                ? 0
                : _statUpgradeSystem.GetUpgradeCount(type);
        }

        private bool IsStatUpgradeLimitReached(StatType type)
        {
            return !_statUpgradeSystem ||
                   _statUpgradeSystem.IsUpgradeLimitReached(type);
        }

        public float GetStatValue(StatType type)
        {
            return !_statUpgradeSystem
                ? 0f
                : _statUpgradeSystem.GetStatValue(type);
        }

        public void IncreaseStat(StatType type, int index)
        {
            if (!_statUpgradeSystem)
                return;

            if (!IsAvailableStat(index))
            {
                Debug.LogWarning(
                    $"[GeneticSystem] Характеристика с индексом {index} недоступна.",
                    this);

                return;
            }

            if (IsStatUpgradeLimitReached(type))
            {
                Debug.Log(
                    $"[GeneticSystem] Характеристика {type} достигла " +
                    $"максимального количества прокачек " +
                    $"({StatUpgradeSystem.MaxUpgradeCount}).",
                    this);

                return;
            }

            if (!_statUpgradeSystem.TryIncrease(type, index))
                return;

            Debug.Log(
                $"[GeneticSystem] Улучшена характеристика {type}. " +
                $"Прокачек: {GetStatUpgradeCount(type)}/" +
                $"{StatUpgradeSystem.MaxUpgradeCount}. " +
                $"Новый индекс: {YG2.saves.IdSavedStatCount}",
                this);

            if (!_scrollController)
                return;

            _scrollController.EnsureVisibleRange();
            _scrollController.RefreshAndScroll(true);
        }

        public void OpenPreview(StatType type, int index, Vector3 statPosition)
        {
            if (!_geneticPreview ||
                !_statsDatabase ||
                _statsDatabase.GetStat(type) == null)
            {
                Debug.LogWarning(
                    "[GeneticSystem] Не удалось открыть превью характеристики.",
                    this);

                return;
            }

            _geneticPreview.gameObject.SetActive(true);
            _geneticPreview.Open(type, index, statPosition);
        }

        private void RefreshUI()
        {
            if (_scrollController)
                _scrollController.RefreshUI();

            if (_additionSystem)
                _additionSystem.RefreshAdditions();
        }
    }
}
