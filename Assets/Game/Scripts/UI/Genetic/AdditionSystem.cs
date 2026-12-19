
using System;
using System.Collections.Generic;
using System.Linq;
using Game.Scripts.UI.Items;
using UnityEngine;
using UnityEngine.UI;
using YG;

namespace Game.Scripts.UI.Genetic
{
    public class AdditionSystem : MonoBehaviour
    {
        [Serializable]
        private class AdditionCategory
        {
            [Header("Идентификация")]
            [SerializeField] private string _categoryId = "Gold";

            [Header("Интервал появления")]
            [SerializeField, Min(1)]
            private int _upgradeInterval = 1;

            [Header("Смещение разблокировки")]
            [SerializeField] private int _unlockOffset = -1;

            [Header("Компоненты")]
            [SerializeField] private AdditionData _data;
            [SerializeField] private AdditionBar _prefab;
            [SerializeField] private RectTransform _container;

            private readonly List<AdditionBar> _bars = new();

            public string CategoryId => _categoryId;
            public int UpgradeInterval => Mathf.Max(1, _upgradeInterval);
            public int UnlockOffset => _unlockOffset;

            public AdditionData Data => _data;
            public AdditionBar Prefab => _prefab;
            public RectTransform Container => _container;

            public List<AdditionBar> Bars => _bars;
        }

        [Header("Зависимости")]
        [SerializeField] private GeneticElementSpawner _spawner;
        [SerializeField] private GeneticPreview _geneticPreview;
        [SerializeField] private GeneticScrollController _scrollController;

        [Header("Категории")]
        [SerializeField] private List<AdditionCategory> _categories = new();

        [Header("Отладка")]
        [SerializeField] private bool _debugUnlocks;

        private bool _isInitialized;

        private void OnEnable()
        {
            if (_scrollController)
                _scrollController.OnCreatedStatCountChanged += SyncAdditions;

            if (_isInitialized)
                RefreshAdditions();
        }

        private void OnDisable()
        {
            if (_scrollController)
                _scrollController.OnCreatedStatCountChanged -= SyncAdditions;
        }

        public void Initialize()
        {
            if (_isInitialized)
            {
                RefreshAdditions();
                return;
            }

            if (!_spawner || !_scrollController)
            {
                Debug.LogError("[AdditionSystem] Не назначены зависимости!", this);
                return;
            }

            YG2.saves.SavedAdditions ??= new List<SavesYG.SavedAddition>();

            ValidateCategories();

            var createdStatCount = _scrollController.CreatedStatCount;

            foreach (var category in _categories.Where(ValidateCategory))
            {
                category.Bars.Clear();

                RestoreCategory(category, createdStatCount);
            }

            _isInitialized = true;
            SyncAdditions(createdStatCount);
        }

        private void ValidateCategories()
        {
            var ids = new HashSet<string>();

            foreach (var category in _categories
                         .Where(category => category != null)
                         .Where(category => !ids.Add(category.CategoryId)))
            {
                Debug.LogError($"[AdditionSystem] Повторяется CategoryId: {category.CategoryId}", this);
            }
        }

        private bool ValidateCategory(AdditionCategory category)
        {
            if (category != null && !string.IsNullOrEmpty(category.CategoryId) &&
                category.Data &&
                category.Prefab &&
                category.Container)
            {
                return true;
            }

            Debug.LogWarning("[AdditionSystem] Некорректная категория дополнений.", this);
            return false;
        }

        private void RestoreCategory(AdditionCategory category, int createdStatCount)
        {
            var saves = YG2.saves.SavedAdditions;
            var restoredThresholds = new HashSet<int>();

            foreach (var saved in saves)
            {
                if (saved == null ||
                    saved.CategoryId != category.CategoryId)
                    continue;

                var requiredCount = saved.RequiredStatCount;

                if (requiredCount <= 0)
                {
                    Debug.LogWarning($"[AdditionSystem] Некорректный порог у {category.CategoryId}.", this);
                    continue;
                }

                if (requiredCount > createdStatCount)
                    continue;

                if (!restoredThresholds.Add(requiredCount))
                {
                    Debug.LogWarning(
                        $"[AdditionSystem] Дубликат {category.CategoryId}, " +
                        $"RequiredStatCount={requiredCount}.",
                        this);

                    continue;
                }

                if (!category.Data.TryGetReward(saved.RewardId, out var definition))
                {
                    Debug.LogWarning($"[AdditionSystem] Не найдена награда {saved.RewardId}.", this);
                    continue;
                }

                var count = Mathf.Max(1, saved.Count);

                if (saved.Count != count)
                    saved.Count = count;

                CreateBar(category, definition, count, requiredCount, saved.IsClaimed, false);
            }
        }

        private void SyncAdditions(int createdStatCount)
        {
            if (!_isInitialized)
                return;

            createdStatCount = Mathf.Max(0, createdStatCount);

            foreach (var category in _categories.Where(ValidateCategory))
            {
                CreateMissingAdditions(category, createdStatCount);
                RefreshCategory(category);
                RebuildLayout(category);
            }

            YG2.SaveProgress();
        }

        private void CreateMissingAdditions(AdditionCategory category, int createdStatCount)
        {
            var interval = category.UpgradeInterval;
            var offset = category.UnlockOffset;

            var firstRequiredCount = interval + offset;

            if (createdStatCount < firstRequiredCount)
                return;

            var maxRewardIndex = (createdStatCount - offset) / interval;

            var existingThresholds = new HashSet<int>();

            foreach (var bar in category.Bars.Where(bar => bar))
                existingThresholds.Add(bar.RequiredStatCount);

            for (var i = 1; i <= maxRewardIndex; i++)
            {
                var requiredStatCount = i * interval + offset;

                if (requiredStatCount <= 0 ||
                    requiredStatCount > createdStatCount)
                    continue;

                if (!existingThresholds.Add(requiredStatCount))
                    continue;

                var saved = YG2.saves.SavedAdditions.Find(x =>
                    x != null &&
                    x.CategoryId == category.CategoryId &&
                    x.RequiredStatCount == requiredStatCount);

                if (saved != null)
                {
                    if (category.Data.TryGetReward(saved.RewardId, out var savedDefinition))
                    {
                        CreateBar(category, savedDefinition, Mathf.Max(1, saved.Count),
                            requiredStatCount, saved.IsClaimed, false);

                        continue;
                    }

                    Debug.LogWarning(
                        $"[AdditionSystem] Не найдена сохранённая награда " +
                        $"{saved.RewardId} для порога {requiredStatCount}.",
                        this);

                    continue;
                }

                if (!category.Data.TryGetRandomReward(
                        out var definition,
                        out var count))
                {
                    Debug.LogWarning(
                        $"[AdditionSystem] Не удалось получить награду: " +
                        $"{category.CategoryId}.",
                        this);

                    break;
                }

                count = Mathf.Max(1, count);

                if (_debugUnlocks)
                {
                    Debug.Log(
                        $"[AdditionSystem] New reward | " +
                        $"Category: {category.CategoryId} | " +
                        $"Reward: {definition.name} | " +
                        $"Count: {count} | " +
                        $"RequiredStatCount: {requiredStatCount}",
                        this);
                }

                CreateBar(category, definition, count, requiredStatCount);
            }
        }

        private bool CreateBar(AdditionCategory category, RewardDefinition definition, int count,
            int requiredStatCount, bool isClaimed = false, bool save = true)
        {
            if (!definition)
                return false;

            count = Mathf.Max(1, count);

            var bar = _spawner.Spawn(
                category.Prefab,
                category.Container);

            if (!bar)
                return false;

            bar.Init(this, definition, count, requiredStatCount, isClaimed);
            category.Bars.Add(bar);

            if (save)
                SaveAddition(category, definition, count, requiredStatCount, isClaimed);

            return true;
        }

        private void SaveAddition(AdditionCategory category, RewardDefinition definition, 
            int count, int requiredStatCount, bool isClaimed)
        {
            if (!definition || string.IsNullOrEmpty(definition.Id))
            {
                Debug.LogError("[AdditionSystem] У RewardDefinition отсутствует ID.", this);
                return;
            }

            count = Mathf.Max(1, count);

            var saves = YG2.saves.SavedAdditions;

            var saved = saves.Find(x =>
                x != null &&
                x.CategoryId == category.CategoryId &&
                x.RequiredStatCount == requiredStatCount);

            if (saved == null)
            {
                saved = new SavesYG.SavedAddition
                {
                    CategoryId = category.CategoryId,
                    RequiredStatCount = requiredStatCount,
                    UnlockIndex = requiredStatCount - 1
                };

                saves.Add(saved);
            }

            saved.RewardId = definition.Id;
            saved.Count = count;
            saved.IsClaimed = isClaimed;
            saved.RequiredStatCount = requiredStatCount;

            YG2.SaveProgress();
        }

        private void RefreshCategory(AdditionCategory category)
        {
            var currentCount = YG2.saves.IdSavedStatCount;

            foreach (var bar in category.Bars)
            {
                if (!bar)
                    continue;

                var unlocked = currentCount >= bar.RequiredStatCount;

                bar.SetLocked(!unlocked);

                if (_debugUnlocks)
                {
                    Debug.Log(
                        $"[AdditionSystem] {category.CategoryId} | " +
                        $"Required: {bar.RequiredStatCount} | " +
                        $"Current: {currentCount} | " +
                        $"Unlocked: {unlocked} | " +
                        $"Claimed: {bar.IsClaimed}",
                        this);
                }
            }
        }

        public void RefreshAdditions()
        {
            if (!_isInitialized || YG2.saves == null)
                return;

            foreach (var category in _categories.Where(category => category != null))
                RefreshCategory(category);
        }

        public void OnStatUpgraded()
        {
            if (!_isInitialized)
                return;

            SyncAdditions(_scrollController.CreatedStatCount);
        }

        public void OpenPreview(AdditionBar bar, RewardDefinition definition, int count, Vector3 startPosition)
        {
            if (!bar || !definition || !_geneticPreview)
                return;

            _geneticPreview.gameObject.SetActive(true);
            _geneticPreview.Open(definition, Mathf.Max(1, count), this, bar, startPosition);
        }

        public bool ClaimAddition(AdditionBar bar)
        {
            if (!_isInitialized || !bar)
                return false;

            if (bar.IsLocked || bar.IsClaimed)
                return false;

            foreach (var category in _categories.Where(
                         category => category != null &&
                                     category.Bars.Contains(bar)))
            {
                if (!bar.Definition)
                    return false;

                bar.SetClaimed(true);

                SaveAddition(
                    category,
                    bar.Definition,
                    bar.Count,
                    bar.RequiredStatCount,
                    true);

                RefreshCategory(category);
                RebuildLayout(category);

                YG2.SaveProgress();

                if (_debugUnlocks)
                {
                    Debug.Log(
                        $"[AdditionSystem] Claimed | " +
                        $"Category: {category.CategoryId} | " +
                        $"Reward: {bar.Definition.name} | " +
                        $"Count: {bar.Count}",
                        this);
                }

                return true;
            }

            Debug.LogWarning("[AdditionSystem] Не удалось найти категорию награды.", this);
            return false;
        }

        private static void RebuildLayout(AdditionCategory category)
        {
            if (!category.Container)
                return;

            LayoutRebuilder.ForceRebuildLayoutImmediate(
                category.Container);

            Canvas.ForceUpdateCanvases();
        }
    }
}
