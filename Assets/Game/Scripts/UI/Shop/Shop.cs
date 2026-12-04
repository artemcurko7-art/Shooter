using System.Collections.Generic;
using System.Linq;
using Game.Scripts.UI.Animation;
using Game.Scripts.UI.TabContext;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI.Shop
{
    public class Shop : MonoBehaviour
    {
        [SerializeField] private TabView _tabView;
        [SerializeField] private List<Transform> _items;
        [SerializeField] private CategoryMenuScroller _scroller;
        [SerializeField] private ShopPreview _preview;
        [SerializeField] private ContentDisplayer _displayer;
        [SerializeField] private RectTransform _content;

        public bool IsPreviewAnimating => _preview && _preview.IsEffectAnimating;

        private void Awake()
        {
            if (!_content)
            {
                Debug.LogWarning(
                    "[Shop] Поле _content не назначено в Инспекторе! Пересчёт размеров невозможен.",
                    this);
                return;
            }

            _scroller.Refresh();
            InitializeItemsTransform();
        }

        private void OnEnable()
        {
            if (_tabView != null)
                _tabView.Opened += PlayOpenAnimation;
        }

        private void OnDisable()
        {
            if (_tabView != null)
                _tabView.Opened -= PlayOpenAnimation;
        }

        private void InitializeItemsTransform()
        {
            if (_items == null)
                _items = new List<Transform>();
            else
                _items.Clear();

            var blocks = GetComponentsInChildren<BuyItemBlock>(true);

            foreach (var block in blocks)
            {
                if (!block)
                    continue;

                block.InitializeBars(out var items);

                foreach (var item in items.Where(item => item))
                {
                    _items.Add(item);
                }
            }

            RecalculateSize();

            if (!_displayer || _items.Count == 0)
                return;

            _displayer.InitTargets(_items);

            RecalculateSize();
        }

        private void RecalculateSize()
        {
            if (!_content)
                return;

            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(_content);
            Canvas.ForceUpdateCanvases();
        }

        private void PlayOpenAnimation()
        {
            if (!_displayer)
                return;

            RecalculateSize();
            _displayer.Play();
        }

        public void OpenPreview(
            BuyItemData data,
            BuyItemData.BuyItem buyItem,
            Vector3 startPosition)
        {
            if (!_preview || !data || buyItem == null)
                return;

            var definition = data.GetDefinition(buyItem);

            if (!buyItem.IsValid(definition))
                return;

            _preview.Open(data, buyItem, startPosition);
        }
    }
}
