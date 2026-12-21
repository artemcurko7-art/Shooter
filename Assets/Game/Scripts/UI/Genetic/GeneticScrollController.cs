
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Game.Scripts.MV.StatContext;
using Game.Scripts.UI.Animation;
using UnityEngine;
using UnityEngine.UI;
using YG;

namespace Game.Scripts.UI.Genetic
{
    public class GeneticScrollController : MonoBehaviour
    {
        private const int MaxStatCount = 900;

        private readonly List<StatBar> _statBars = new();

        [Header("Настройки характеристик")]
        [SerializeField, Min(1)] private int _poolSize = 20;
        [SerializeField, Min(1)] private int _additionallyStatVisibleCount = 5;

        [Header("Зависимости")]
        [SerializeField] private StatsDatabase _statsDatabase;
        [SerializeField] private StatBar _statBarPrefab;
        [SerializeField] private RectTransform _statContainer;
        [SerializeField] private ScrollRect _scrollRect;
        [SerializeField] private SmoothScroll _smoothScroll;
        [SerializeField] private GeneticSystem _geneticSystem;

        private bool _isInitialized;
        private Coroutine _scrollCoroutine;
        private int _poolFirstStatIndex;

        public int CreatedStatCount => LastCreatedStatIndex + 1;
        public int PoolFirstStatIndex => _poolFirstStatIndex;

        public int FirstCreatedStatIndex
        {
            get
            {
                return _statBars
                    .Where(bar => bar)
                    .Select(bar => bar.Index)
                    .DefaultIfEmpty(0)
                    .Min();
            }
        }

        public int LastCreatedStatIndex
        {
            get
            {
                return _statBars
                    .Where(bar => bar)
                    .Select(bar => bar.Index)
                    .DefaultIfEmpty(-1)
                    .Max();
            }
        }

        public event Action<int> OnCreatedStatCountChanged;

        public void Initialize()
        {
            if (_isInitialized)
                return;

            if (!ValidateDependencies())
                return;

            InitializePool();

            if (_statBars.Count == 0)
                return;

            _isInitialized = true;

            NotifyCreatedStatCountChanged();
            RefreshAndScroll(false);
        }

        public void RefreshAndScroll(bool animated)
        {
            RefreshUI();

            if (_scrollCoroutine != null)
                StopCoroutine(_scrollCoroutine);

            _scrollCoroutine = StartCoroutine(CheckScrollOnEnable(animated));
        }

        public void RefreshUI()
        {
            foreach (var bar in _statBars.Where(bar => bar))
                bar.Refresh();
        }

        public void EnsureVisibleRange()
        {
            if (!_statsDatabase || _statsDatabase.Count == 0)
                return;

            var currentUnlocked = Mathf.Clamp(
                YG2.saves.IdSavedStatCount,
                0,
                MaxStatCount);

            var requiredLastIndex = Mathf.Min(
                currentUnlocked + _additionallyStatVisibleCount,
                MaxStatCount - 1);

            var maxIndexInPool = LastCreatedStatIndex;
            var layoutChanged = false;

            while (maxIndexInPool < requiredLastIndex)
            {
                var newIndex = maxIndexInPool + 1;
                var statIndex = newIndex % _statsDatabase.Count;
                var stat = _statsDatabase.GetStatAt(statIndex);

                if (stat == null)
                    break;

                var statBar = Instantiate(_statBarPrefab, _statContainer);
                statBar.Init(_geneticSystem, stat.type, newIndex);

                _statBars.Add(statBar);

                maxIndexInPool = newIndex;
                layoutChanged = true;
            }

            if (layoutChanged)
            {
                EnsureLayout();
                NotifyCreatedStatCountChanged();
            }

            RefreshUI();
        }

        private int GetFirstUnclaimedRewardIndex(int currentUnlocked)
        {
            if (YG2.saves?.SavedAdditions == null)
                return -1;

            return YG2.saves.SavedAdditions
                .Where(saved =>
                    saved != null &&
                    !saved.IsClaimed &&
                    saved.RequiredStatCount > 0 &&
                    saved.RequiredStatCount <= currentUnlocked)
                .Select(saved => saved.RequiredStatCount - 1)
                .DefaultIfEmpty(-1)
                .Min();
        }

        private void NotifyCreatedStatCountChanged()
        {
            OnCreatedStatCountChanged?.Invoke(CreatedStatCount);
        }

        private bool ValidateDependencies()
        {
            if (_statsDatabase &&
                _statsDatabase.Count > 0 &&
                _statBarPrefab &&
                _statContainer &&
                _scrollRect &&
                _scrollRect.content &&
                _scrollRect.viewport &&
                _geneticSystem)
            {
                return true;
            }

            Debug.LogError(
                "[GeneticScrollController] Не назначены необходимые зависимости!",
                this);

            return false;
        }

        private void InitializePool()
        {
            if (_statsDatabase.Count == 0)
            {
                Debug.LogError(
                    "[GeneticScrollController] База характеристик пуста!",
                    this);

                return;
            }

            _statBars.Clear();

            var currentUnlocked = Mathf.Clamp(
                YG2.saves.IdSavedStatCount,
                0,
                MaxStatCount);

            var totalToCreate = Mathf.Min(
                MaxStatCount,
                Mathf.Max(
                    _poolSize,
                    currentUnlocked + _additionallyStatVisibleCount + 1));

            _poolFirstStatIndex = Mathf.Max(0, totalToCreate - _poolSize);

            var firstUnclaimedIndex = GetFirstUnclaimedRewardIndex(currentUnlocked);

            var startIndex = firstUnclaimedIndex >= 0
                ? Mathf.Min(_poolFirstStatIndex, firstUnclaimedIndex)
                : _poolFirstStatIndex;

            for (var i = startIndex; i < totalToCreate; i++)
            {
                var statIndex = i % _statsDatabase.Count;
                var stat = _statsDatabase.GetStatAt(statIndex);

                if (stat == null)
                    continue;

                var statBar = Instantiate(_statBarPrefab, _statContainer);
                statBar.Init(_geneticSystem, stat.type, i);

                _statBars.Add(statBar);
            }

            RefreshUI();
            EnsureLayout();
        }

        private IEnumerator CheckScrollOnEnable(bool animated)
        {
            yield return null;
            yield return new WaitForEndOfFrame();

            EnsureVisibleRange();
            EnsureLayout();

            yield return null;

            ScrollToNextAvailable(animated);

            _scrollCoroutine = null;
        }

        private void EnsureLayout()
        {
            if (_statContainer)
                LayoutRebuilder.ForceRebuildLayoutImmediate(_statContainer);

            if (_scrollRect && _scrollRect.content)
                LayoutRebuilder.ForceRebuildLayoutImmediate(_scrollRect.content);

            Canvas.ForceUpdateCanvases();
        }

        private void ScrollToNextAvailable(bool animated)
        {
            if (!_statContainer ||
                !_scrollRect ||
                !_scrollRect.content ||
                !_scrollRect.viewport)
            {
                return;
            }

            var nextStatIndex = YG2.saves.IdSavedStatCount;

            if (nextStatIndex >= MaxStatCount)
                return;

            var targetBar = _statBars.Find(
                bar => bar && bar.Index == nextStatIndex);

            if (!targetBar)
                return;

            var statTransform = targetBar.transform as RectTransform;

            if (!statTransform)
                return;

            var contentRect = _scrollRect.content;
            var viewportRect = _scrollRect.viewport;

            var corners = new Vector3[4];
            statTransform.GetWorldCorners(corners);

            var elementCenter = (corners[0] + corners[2]) * 0.5f;
            var viewportPoint = viewportRect.InverseTransformPoint(elementCenter);

            var deltaY = viewportPoint.y - viewportRect.rect.center.y;

            if (Mathf.Abs(deltaY) < 1f)
                return;

            var targetY = contentRect.anchoredPosition.y - deltaY;
            targetY = GetClampedScrollY(contentRect, targetY);

            if (animated && _smoothScroll)
            {
                _smoothScroll.ScrollToY(targetY);
                return;
            }

            if (_smoothScroll)
            {
                _smoothScroll.SetPositionY(targetY);
                return;
            }

            contentRect.anchoredPosition = new Vector2(
                contentRect.anchoredPosition.x,
                targetY);
        }

        private float GetClampedScrollY(
            RectTransform content,
            float targetY)
        {
            var contentHeight = content.rect.height;
            var viewportHeight = _scrollRect.viewport.rect.height;

            if (contentHeight <= viewportHeight)
                return content.anchoredPosition.y;

            var minY = -(contentHeight - viewportHeight);

            return Mathf.Clamp(targetY, minY, 0f);
        }

        private void OnDisable()
        {
            if (_scrollCoroutine == null)
                return;

            StopCoroutine(_scrollCoroutine);
            _scrollCoroutine = null;
        }
    }
}
