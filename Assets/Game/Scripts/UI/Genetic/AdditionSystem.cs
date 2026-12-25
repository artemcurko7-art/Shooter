
using System;
using System.Collections.Generic;
using System.Linq;
using Game.Scripts.UI.Items;
using Game.Scripts.UI.TabContext;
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
            [SerializeField, Min(1)] private int _upgradeInterval = 1;

            [Header("Смещение разблокировки")]
            [SerializeField] private int _unlockOffset = -1;

            [Header("Компоненты")]
            [SerializeField] private AdditionData _data;
            [SerializeField] private AdditionBar _prefab;
            [SerializeField] private RectTransform _container;

            private readonly List<AdditionBar> _bars = new();
            private readonly HashSet<int> _createdSlots = new();

            public string CategoryId => _categoryId;
            public int UpgradeInterval => Mathf.Max(1, _upgradeInterval);
            public int UnlockOffset => _unlockOffset;
            public AdditionData Data => _data;
            public AdditionBar Prefab => _prefab;
            public RectTransform Container => _container;
            public List<AdditionBar> Bars => _bars;
            public HashSet<int> CreatedSlots => _createdSlots;
        }

        [Header("Зависимости")]
        [SerializeField] private TabView _view;
        [SerializeField] private GeneticElementSpawner _spawner;
        [SerializeField] private GeneticPreview _geneticPreview;
        [SerializeField] private GeneticScrollController _scrollController;
        [SerializeField] private AdditionIndicator _additionIndicator;

        [Header("Категории")]
        [SerializeField] private List<AdditionCategory> _categories = new();

        [Header("Отладка")]
        [SerializeField] private bool _debugUnlocks;

        private bool _isInitialized;

        private void OnEnable()
        {
            if (_scrollController)
                _scrollController.OnCreatedStatCountChanged += SyncAdditions;

            if(_view)
                _view.Opened += OnGeneticMenuOpened;
            
            if (_isInitialized)
                RefreshAdditions();
        }

        private void OnDisable()
        {
            if (_scrollController)
                _scrollController.OnCreatedStatCountChanged -= SyncAdditions;

            if(_view)
                _view.Opened -= OnGeneticMenuOpened;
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

            foreach (var category in _categories.Where(ValidateCategory))
            {
                category.Bars.Clear();
                category.CreatedSlots.Clear();
            }

            _isInitialized = true;

            SyncAdditions(_scrollController.CreatedStatCount);
        }

        private void ValidateCategories()
        {
            var ids = new HashSet<string>();

            foreach (var category in _categories
                         .Where(category => category != null)
                         .Where(category => !ids.Add(category.CategoryId)))
            {
                Debug.LogError(
                    $"[AdditionSystem] Повторяется CategoryId: {category.CategoryId}",
                    this);
            }
        }

        private bool ValidateCategory(AdditionCategory category)
        {
            if (category != null &&
                !string.IsNullOrEmpty(category.CategoryId) &&
                category.Data &&
                category.Prefab &&
                category.Container)
            {
                return true;
            }

            Debug.LogWarning(
                "[AdditionSystem] Некорректная категория дополнений.",
                this);

            return false;
        }

        private void SyncAdditions(int createdStatCount)
        {
            if (!_isInitialized || !_scrollController)
                return;

            int firstIndex = _scrollController.FirstCreatedStatIndex;
            int lastIndex = _scrollController.LastCreatedStatIndex;

            if (lastIndex < firstIndex)
                return;

            foreach (var category in _categories.Where(ValidateCategory))
            {
                CreateMissingSlots(category, firstIndex, lastIndex);
                RefreshCategory(category);
                RebuildLayout(category);
            }

            RefreshIndicator();

            YG2.SaveProgress();
        }

        private void CreateMissingSlots(
            AdditionCategory category,
            int firstStatIndex,
            int lastStatIndex)
        {
            int poolFirstIndex = _scrollController.PoolFirstStatIndex;

            for (int statIndex = firstStatIndex; statIndex <= lastStatIndex; statIndex++)
            {
                if (category.CreatedSlots.Contains(statIndex))
                    continue;

                int requiredStatCount = statIndex + 1;

                if (!IsRewardIndex(category, requiredStatCount))
                {
                    CreateEmptySlot(category, statIndex);
                    continue;
                }

                bool isInsidePool = statIndex >= poolFirstIndex;

                var saved = YG2.saves.SavedAdditions.Find(x =>
                    x != null &&
                    x.CategoryId == category.CategoryId &&
                    x.RequiredStatCount == requiredStatCount);

                if (saved != null)
                {
                    if (CreateReward(category, requiredStatCount))
                        continue;
                }
                else if (isInsidePool)
                {
                    if (CreateReward(category, requiredStatCount))
                        continue;
                }

                CreateEmptySlot(category, statIndex);
            }
        }

        private bool IsRewardIndex(AdditionCategory category, int requiredStatCount)
        {
            int value = requiredStatCount - category.UnlockOffset;

            return value > 0 && value % category.UpgradeInterval == 0;
        }

        private bool CreateReward(AdditionCategory category, int requiredStatCount)
        {
            var saved = YG2.saves.SavedAdditions.Find(x =>
                x != null &&
                x.CategoryId == category.CategoryId &&
                x.RequiredStatCount == requiredStatCount);

            RewardDefinition definition;
            int count;
            bool isClaimed;

            if (saved != null)
            {
                if (!category.Data.TryGetReward(saved.RewardId, out definition))
                {
                    Debug.LogWarning(
                        $"[AdditionSystem] Не найдена награда {saved.RewardId}.",
                        this);

                    return false;
                }

                count = Mathf.Max(1, saved.Count);
                isClaimed = saved.IsClaimed;
            }
            else
            {
                if (!category.Data.TryGetRandomReward(out definition, out count))
                {
                    Debug.LogWarning(
                        $"[AdditionSystem] Не удалось получить награду: {category.CategoryId}.",
                        this);

                    return false;
                }

                count = Mathf.Max(1, count);
                isClaimed = false;
            }

            return CreateBar(
                category,
                definition,
                count,
                requiredStatCount,
                isClaimed,
                saved == null);
        }

        private bool CreateBar(
            AdditionCategory category,
            RewardDefinition definition,
            int count,
            int requiredStatCount,
            bool isClaimed = false,
            bool save = true)
        {
            if (!definition)
                return false;

            count = Mathf.Max(1, count);

            var bar = _spawner.Spawn(category.Prefab, category.Container);

            if (!bar)
                return false;

            bar.Init(
                this,
                definition,
                count,
                requiredStatCount,
                isClaimed);

            category.Bars.Add(bar);
            category.CreatedSlots.Add(requiredStatCount - 1);

            if (save)
            {
                SaveAddition(
                    category,
                    definition,
                    count,
                    requiredStatCount,
                    isClaimed,
                    false);
            }

            return true;
        }

        private void CreateEmptySlot(AdditionCategory category, int statIndex)
        {
            var prefabTransform = category.Prefab.transform as RectTransform;

            if (!prefabTransform)
                return;

            var slot = new GameObject(
                $"EmptySlot_{category.CategoryId}_{statIndex}",
                typeof(RectTransform));

            var rectTransform = slot.GetComponent<RectTransform>();

            rectTransform.SetParent(category.Container, false);
            rectTransform.sizeDelta = prefabTransform.sizeDelta;
            rectTransform.localScale = prefabTransform.localScale;
            rectTransform.localRotation = Quaternion.identity;
            rectTransform.anchoredPosition = Vector2.zero;

            category.CreatedSlots.Add(statIndex);
        }

        private void SaveAddition(
            AdditionCategory category,
            RewardDefinition definition,
            int count,
            int requiredStatCount,
            bool isClaimed,
            bool saveProgress = true)
        {
            if (!definition || string.IsNullOrEmpty(definition.Id))
            {
                Debug.LogError(
                    "[AdditionSystem] У RewardDefinition отсутствует ID.",
                    this);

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

            if (saveProgress)
                YG2.SaveProgress();
        }

        private void RefreshCategory(AdditionCategory category)
        {
            int currentCount = YG2.saves.IdSavedStatCount;

            foreach (var bar in category.Bars)
            {
                if (!bar)
                    continue;

                bool unlocked = currentCount >= bar.RequiredStatCount;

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

        public IEnumerable<AdditionBar> GetAllBars()
        {
            foreach (var category in _categories)
            {
                if (category == null)
                    continue;

                foreach (var bar in category.Bars)
                {
                    if (bar)
                        yield return bar;
                }
            }
        }

        private void RefreshIndicator()
        {
            if (_additionIndicator)
                _additionIndicator.Refresh(GetAllBars());
        }

        public void OnGeneticMenuOpened()
        {
            if (!_isInitialized)
                return;

            RefreshIndicator();
        }

        public void OnStatUpgraded()
        {
            if (!_isInitialized || !_scrollController)
                return;

            SyncAdditions(_scrollController.CreatedStatCount);
        }

        public void OpenPreview(
            AdditionBar bar,
            RewardDefinition definition,
            int count,
            Vector3 startPosition)
        {
            if (!bar || !definition || !_geneticPreview)
                return;

            _geneticPreview.gameObject.SetActive(true);

            _geneticPreview.Open(
                definition,
                Mathf.Max(1, count),
                this,
                bar,
                startPosition);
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
                    true,
                    false);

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

            Debug.LogWarning(
                "[AdditionSystem] Не удалось найти категорию награды.",
                this);

            return false;
        }

        private static void RebuildLayout(AdditionCategory category)
        {
            if (!category.Container)
                return;

            LayoutRebuilder.MarkLayoutForRebuild(category.Container);
        }
    }
}
