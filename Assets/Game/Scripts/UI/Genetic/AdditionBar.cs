using Game.Scripts.UI.Items;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI.Genetic
{
    [RequireComponent(typeof(RectTransform))]
    public class AdditionBar : MonoBehaviour, IGeneticElement
    {
        [Header("Компоненты")]
        [SerializeField] private Button _button;
        [SerializeField] private Image _icon;
        [SerializeField] private TMP_Text _count;

        [Header("Блокировка")]
        [SerializeField] private GameObject _lockIcon;
        [SerializeField] private CanvasGroup _lockedCanvasGroup;

        [Header("Получение")]
        [SerializeField] private GameObject _checkmark;

        [Header("Рамка")]
        [SerializeField] private Image _frame;
        [SerializeField] private Sprite _whiteFrame;
        [SerializeField] private Color _unlockedFrameColor = Color.green.WithAlpha(100);
        [SerializeField] private Color _defaultFrameColor = Color.white.WithAlpha(100);

        private AdditionSystem _additionSystem;
        private RectTransform _rectTransform;

        private Sprite _lockedFrameSprite;
        private Color _lockedFrameColor;

        public RewardDefinition Definition { get; private set; }
        public int Count { get; private set; }
        public int RequiredStatCount { get; private set; }

        public bool IsLocked { get; private set; }
        public bool IsClaimed { get; private set; }

        private void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();

            if (_frame)
            {
                _lockedFrameSprite = _frame.sprite;
                _lockedFrameColor = _frame.color;
            }

            if (_button)
                _button.onClick.AddListener(OnClick);
        }

        private void OnDestroy()
        {
            if (_button)
                _button.onClick.RemoveListener(OnClick);
        }

        public void Init(
            AdditionSystem additionSystem,
            RewardDefinition definition,
            int count,
            int requiredStatCount,
            bool isClaimed = false)
        {
            _additionSystem = additionSystem;
            Definition = definition;
            Count = Mathf.Max(1, count);
            RequiredStatCount = Mathf.Max(0, requiredStatCount);

            IsLocked = true;
            IsClaimed = isClaimed;

            Refresh();
            UpdateVisualState();
        }

        public void Refresh()
        {
            if (!Definition)
                return;

            if (_icon)
                _icon.sprite = Definition.GetIcon(Count);

            if (_count)
            {
                _count.text = $"x{Count}";
                _count.gameObject.SetActive(true);
            }
        }

        public void UpdateDisplay()
        {
            Refresh();
        }

        public void SetLocked(bool isLocked)
        {
            IsLocked = isLocked;
            UpdateVisualState();
        }

        public void SetClaimed(bool isClaimed)
        {
            IsClaimed = isClaimed;
            UpdateVisualState();
        }

        private void UpdateVisualState()
        {
            if (_lockIcon)
                _lockIcon.SetActive(IsLocked);

            if (_lockedCanvasGroup)
            {
                _lockedCanvasGroup.alpha = IsLocked ? 0.4f : 1f;
                _lockedCanvasGroup.blocksRaycasts = !IsLocked;
            }

            if (_checkmark)
                _checkmark.SetActive(IsClaimed);

            UpdateFrame();
            UpdateButtonState();
        }

        private void UpdateFrame()
        {
            if (!_frame)
                return;

            if (IsClaimed)
            {
                _frame.sprite = _whiteFrame;
                _frame.color = _defaultFrameColor;
                return;
            }

            if (!IsLocked)
            {
                _frame.sprite = _lockedFrameSprite;
                _frame.color = _unlockedFrameColor;
                return;
            }
            
            _frame.sprite = _lockedFrameSprite;
            _frame.color = _lockedFrameColor;
        }

        private void UpdateButtonState()
        {
            if (_button)
                _button.interactable = !IsLocked && !IsClaimed;
        }

        private void OnClick()
        {
            if (IsLocked || IsClaimed)
                return;

            if (!_additionSystem || !Definition)
                return;

            if (!_rectTransform)
                _rectTransform = GetComponent<RectTransform>();

            _additionSystem.OpenPreview(
                this,
                Definition,
                Count,
                _rectTransform.position);
        }
    }
}