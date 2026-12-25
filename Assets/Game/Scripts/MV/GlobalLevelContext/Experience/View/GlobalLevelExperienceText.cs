using DG.Tweening;
using TMPro;
using UnityEngine;

namespace Game.Scripts.MV.GlobalLevelContext.Experience.View
{
    public class GlobalLevelExperienceText : GlobalLevelExperienceView
    {
        [SerializeField] private TMP_Text _text;

        private Sequence _sequence;
        private bool _isAnimating;
        private int _currentValue;
        private int _value;
        private int _maxValue;

        protected override void OnValueChanged(int value, int maxValue)
        {
            _value = value;
            _maxValue = maxValue;
            
            if (_isAnimating)
                return;
            
            if (value >= maxValue)
                PlayLevelUpSequence(value, maxValue);
            else
                PlaySimpleFill(value, maxValue);
        }

        private void PlayLevelUpSequence(int value, int maxValue)
        {
            _isAnimating = true;
            _sequence?.Kill();

            _sequence = DOTween.Sequence();

            _sequence.Append(DOTween.To(
                () => _currentValue,
                x => 
                {
                    _currentValue = x;
                    _text.text = $"{x} / {maxValue}";
                },
                maxValue,
                FillDuration
            ).SetEase(Ease.OutQuad));
            
            _sequence.AppendInterval(TransitionDuration);

            int remainder = value - maxValue;
            int targetAfterLevelUp = Mathf.Clamp(remainder, 0, maxValue);

            _sequence.Append(DOTween.To(
                () => _currentValue,
                x => 
                {
                    _currentValue = x;
                    _text.text = $"{x} / {maxValue}";
                },
                targetAfterLevelUp,
                TransitionDuration // проверить
            ).SetEase(Ease.InOutQuad));

            _sequence.OnComplete(OnComplete);
        }

        private void PlaySimpleFill(int value, int maxValue)
        {
            _isAnimating = true;
            _sequence?.Kill();

            _sequence = DOTween.Sequence();
            _sequence.Append(DOTween.To(
                () => _currentValue,
                x => 
                {
                    _currentValue = x;
                    _text.text = $"{x} / {maxValue}";
                },
                value,
                FillDuration
            ).SetEase(Ease.OutQuad));

            _sequence.OnComplete(OnComplete);
        }

        private void OnComplete()
        {
            _isAnimating = false;
            _text.text = $"{_value} / {_maxValue}";
        }
    }
}