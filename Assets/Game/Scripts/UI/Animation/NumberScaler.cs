using DG.Tweening;
using TMPro;
using UnityEngine;

namespace Game.Scripts.UI.Animation
{
    public class NumberScaler : UIAnimation
    {
        [SerializeField] private Ease _ease = Ease.InOutExpo;
        [SerializeField] private TMP_Text _target;
        [SerializeField] private int _startCount = 0;
        [SerializeField] private float _duration = 3f;

        public void Animate(int endCount)
        {
            if (_target.text == null) return;
            _target.text = _startCount.ToString();

            var currentValue = _startCount;

            DOTween.To(() => currentValue, value =>
                {
                    currentValue = value;
                    _target.text = currentValue.ToString();
                },
                endCount, _duration).SetEase(_ease);
        }
    }
}