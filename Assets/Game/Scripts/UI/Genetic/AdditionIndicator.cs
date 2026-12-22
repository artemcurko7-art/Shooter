
using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI.Genetic
{
    public class AdditionIndicator : MonoBehaviour
    {
        [Header("Компоненты")]
        [SerializeField] private float _scrollOffset;
        [SerializeField] private ScrollRect _scrollRect;
        [SerializeField] private GameObject _indicator;
        [SerializeField] private Button _button;

        [Header("Настройки")]
        [SerializeField, Min(0.1f)] private float _scrollDuration = 0.4f;

        private readonly List<AdditionBar> _bars = new();

        private AdditionBar _targetBar;
        private Coroutine _scrollCoroutine;

        private RectTransform Viewport => _scrollRect.viewport != null
            ? _scrollRect.viewport
            : _scrollRect.GetComponent<RectTransform>();

        private void Awake()
        {
            _button.onClick.AddListener(ScrollToTarget);
            _indicator.SetActive(false);
        }

        private void OnDestroy()
        {
            _button.onClick.RemoveListener(ScrollToTarget);
        }

        private void Update()
        {
            UpdateIndicator();
        }

        public void Refresh(IEnumerable<AdditionBar> bars)
        {
            _bars.Clear();

            if (bars != null)
                _bars.AddRange(bars);

            UpdateIndicator();
        }

        private void UpdateIndicator()
        {
            _targetBar = null;

            float closestDistance = float.MaxValue;

            foreach (AdditionBar bar in _bars)
            {
                if (bar == null || bar.IsLocked || bar.IsClaimed)
                    continue;

                RectTransform barTransform = bar.transform as RectTransform;

                if (barTransform == null || !barTransform.gameObject.activeInHierarchy)
                    continue;

                if (IsVisible(barTransform))
                    continue;

                float distance = Mathf.Abs(
                    barTransform.position.y - Viewport.position.y);

                if (distance >= closestDistance)
                    continue;

                closestDistance = distance;
                _targetBar = bar;
            }

            _indicator.SetActive(_targetBar != null);
        }

        private bool IsVisible(RectTransform target)
        {
            Bounds bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(
                Viewport,
                target);

            Rect viewportRect = Viewport.rect;

            return viewportRect.Overlaps(
                new Rect(bounds.min.x, bounds.min.y, bounds.size.x, bounds.size.y));
        }

        private void ScrollToTarget()
        {
            if (_targetBar == null)
                return;

            if (_scrollCoroutine != null)
                StopCoroutine(_scrollCoroutine);

            _scrollCoroutine = StartCoroutine(ScrollRoutine(_targetBar));
        }

        private IEnumerator ScrollRoutine(AdditionBar bar)
        {
            if (bar == null)
                yield break;

            Canvas.ForceUpdateCanvases();

            Bounds bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(
                Viewport,
                bar.transform);

            float hiddenLength = _scrollRect.content.rect.height - Viewport.rect.height;

            if (hiddenLength <= 0f)
            {
                _scrollCoroutine = null;
                yield break;
            }

            float delta = bounds.center.y - Viewport.rect.center.y + _scrollOffset;
            
            float targetPosition = Mathf.Clamp01(
                _scrollRect.verticalNormalizedPosition + delta / hiddenLength);

            float startPosition = _scrollRect.verticalNormalizedPosition;
            float elapsed = 0f;

            while (elapsed < _scrollDuration)
            {
                if (!bar)
                    break;

                elapsed += Time.unscaledDeltaTime;

                float progress = Mathf.Clamp01(elapsed / _scrollDuration);
                progress = Mathf.SmoothStep(0f, 1f, progress);

                _scrollRect.verticalNormalizedPosition = Mathf.Lerp(
                    startPosition,
                    targetPosition,
                    progress);

                yield return null;
            }

            _scrollRect.verticalNormalizedPosition = targetPosition;
            _scrollCoroutine = null;

            UpdateIndicator();
        }
    }
}
