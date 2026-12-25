using System;
using Game.Scripts.UI.Animation;
using Game.Scripts.UI.TabContext;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI.Achievements
{
    public class AchieveBar : MonoBehaviour
    {
        [SerializeField] private Image _icon;
        [SerializeField] private GameObject _checkMark;
        [SerializeField] private Image _fillImage;
        [SerializeField] private TMP_Text _progressText;
        [SerializeField] private ImageFiller _filler;

        private TabView _view;
        private AchieveData.Achieve _achieve;

        private void OnEnable()
        {
            if (_view)
                _view.Opened += OnTabOpened;
        }

        private void OnDisable()
        {
            if (_view)
                _view.Opened -= OnTabOpened;
        }

        public void Init(AchieveData.Achieve achieve, TabView view)
        {
            _achieve = achieve;
            _view = view;
        }

        public void UpdateVisual()
        {
            if(_achieve == null) 
                return;
            
            var isCompleted = _achieve.currentCount >= _achieve.maxCount;
            
            _icon.sprite = _achieve.icon;
            _progressText.text = $"{_achieve.currentCount}/{_achieve.maxCount}";

            _checkMark.SetActive(isCompleted);
            
            var fillAmount = Mathf.Clamp01((float)_achieve.currentCount / _achieve.maxCount);
            _filler.SetAmount(fillAmount);
        }

        private void OnTabOpened()
        {
            _filler.Animate();
        }
    }
}
