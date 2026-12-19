
using Game.Scripts.MV.StatContext.Type;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI.Genetic
{
    [RequireComponent(typeof(RectTransform))]
    public class StatBar : MonoBehaviour, IIndexedGeneticElement
    {
        [SerializeField] private Button _button;
        [SerializeField] private GameObject _checkMark;
        [SerializeField] private GameObject _lockOverlay;
        [SerializeField] private Image _icon;
        [SerializeField] private Image _frame;
        [SerializeField] private Image _darkFrame;

        private GeneticSystem _geneticSystem;
        private StatType _statType;
        private RectTransform _rectTransform;

        public int Index { get; private set; }

        private void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();
        }

        public void Init(GeneticSystem geneticSystem, StatType statType, int index)
        {
            _geneticSystem = geneticSystem;
            _statType = statType;
            Index = index;

            RefreshIcon();
            Refresh();
        }

        private void RefreshIcon()
        {
            if (!_icon || !_geneticSystem)
                return;

            var statInfo = _geneticSystem.Database.GetStat(_statType);

            if (statInfo != null)
                _icon.sprite = statInfo.icon;
        }

        public void Refresh()
        {
            if (_statType == StatType.None)
                return;

            var isAvailable = GeneticSystem.IsAvailableStat(Index);
            var isAlreadyUnlocked = GeneticSystem.IsAlreadyUnlocked(Index);
            var isNext = GeneticSystem.IsNextStat(Index);

            if (isAvailable)
            {
                if (_button) _button.enabled = true;
                if (_frame) _frame.color = Color.green;
                if (_darkFrame) _darkFrame.enabled = false;
                if (_lockOverlay) _lockOverlay.SetActive(false);
                if (_checkMark) _checkMark.SetActive(false);
            }
            else if (isAlreadyUnlocked)
            {
                if (_button) _button.enabled = false;
                if (_frame) _frame.color = Color.white;
                if (_darkFrame) _darkFrame.enabled = false;
                if (_lockOverlay) _lockOverlay.SetActive(false);
                if (_checkMark) _checkMark.SetActive(true);
            }
            else if (isNext)
            {
                if (_button) _button.enabled = false;
                if (_frame) _frame.color = Color.gray;
                if (_darkFrame) _darkFrame.enabled = true;
                if (_lockOverlay) _lockOverlay.SetActive(true);
                if (_checkMark) _checkMark.SetActive(false);
            }
        }

        public void UpdateDisplay()
        {
            Refresh();
        }

        public void OnClick()
        {
            if (!_geneticSystem || _statType == StatType.None)
                return;

            if (!_rectTransform)
                _rectTransform = GetComponent<RectTransform>();

            _geneticSystem.OpenPreview(
                _statType,
                Index,
                _rectTransform.position);
        }
    }
}
