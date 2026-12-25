using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.MV.GlobalLevelContext.Experience.View
{
    public class GlobalLevelExperienceBar : GlobalLevelExperienceView, ILevelUpAnimationSource
    {
        [SerializeField] private Slider _slider;

        private Sequence _sequence;
        private int _value;
        private int _maxValue;
        private bool _isAnimating;
        
        public event Action LevelUpAnimationCompleted;

        protected override void OnValueChanged(int value, int maxValue)
        {
            _value = value;
            _maxValue = maxValue;
            
            if (_isAnimating)
                return;

            float realValue = Mathf.Clamp01((float)value / maxValue);

            if (value >= maxValue)
                PlayLevelUpSequence(value, maxValue);
            else
                PlaySimpleFill(realValue);
        }

        private void PlayLevelUpSequence(int value, int maxValue)
        {
            _isAnimating = true;
            _sequence?.Kill();

            _sequence = DOTween.Sequence();
            _sequence.Append(_slider.DOValue(1f, FillDuration).SetEase(Ease.OutQuad));
            _sequence.AppendInterval(TransitionDuration);
            
            float remainder = (float)(value - maxValue) / maxValue;
            float targetAfterLevelUp = Mathf.Clamp01(remainder);

            _sequence.Append(_slider.DOValue(targetAfterLevelUp, TransitionDuration).SetEase(Ease.InOutQuad));
            _sequence.OnComplete(OnComplete);
        }

        private void PlaySimpleFill(float target)
        {
            _isAnimating = true;
            
            _sequence?.Kill();
            _sequence = DOTween.Sequence();
            _sequence.Append(_slider.DOValue(target, FillDuration).SetEase(Ease.OutQuad));
            _sequence.OnComplete(() => _isAnimating = false);
        }

        private void OnComplete()
        {
            _isAnimating = false;
            LevelUpAnimationCompleted?.Invoke();
            
            _slider.value = _value / (float)_maxValue;
        }
    }
}