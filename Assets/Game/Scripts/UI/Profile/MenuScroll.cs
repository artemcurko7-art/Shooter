using System;
using System.Collections.Generic;
using Game.Scripts.UI.Animation;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI.Profile
{
    public class MenuScroll : MonoBehaviour
    {
        [Serializable]
        private class PageBinding
        {
            [SerializeField] private Button _button;
            [SerializeField] private RectTransform _page;

            public Button Button => _button;
            public RectTransform Page => _page;
        }

        [SerializeField] private SmoothScroll _scroll;
        [SerializeField] private List<PageBinding> _bindings = new();
        [SerializeField] private int _startPageIndex = 0;

        private int _currentPageIndex = -1;

        private void Awake()
        {
            if (_bindings.Count > 0)
                OpenPage(_startPageIndex);
        }

        private void OnEnable()
        {
            foreach (var binding in _bindings)
            {
                if (binding?.Button != null)
                    binding.Button.onClick.AddListener(() => SelectBinding(binding));
            }
        }

        private void OnDisable()
        {
            foreach (var binding in _bindings)
            {
                if (binding?.Button != null)
                    binding.Button.onClick.RemoveListener(() => SelectBinding(binding));
            }
        }

        public void OpenPage(int index)
        {
            if (index < 0 || index >= _bindings.Count || _bindings[index] == null)
            {
                Debug.LogWarning(
                    $"[MenuScroll] Неверный индекс страницы: {index}. Доступно: 0–{_bindings.Count - 1}",
                    this);
                return;
            }

            SelectBinding(_bindings[index]);
        }

        private void SelectBinding(PageBinding binding)
        {
            if (binding?.Page == null)
                return;

            _currentPageIndex = _bindings.IndexOf(binding);
            ScrollToPage(binding.Page);
        }

        private void ScrollToPage(RectTransform page)
        {
            if (!_scroll || !_scroll.GetScrollRect)
                return;

            var scrollRect = _scroll.GetScrollRect;
            var content = scrollRect.content;
            var viewport = scrollRect.viewport;

            if (!content || !viewport || page == null)
                return;

            var targetCenterLocal = content.InverseTransformPoint(
                page.TransformPoint(page.rect.center));

            var viewportCenterLocal = content.InverseTransformPoint(
                viewport.TransformPoint(viewport.rect.center));

            var targetX = content.anchoredPosition.x + viewportCenterLocal.x - targetCenterLocal.x;

            _scroll.ScrollToX(targetX);
        }
    }
}
