using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using Game.Scripts.UI;

namespace Game.Scripts.UI.Animation
{
    public class ImageFiller : MonoBehaviour
    {
        [SerializeField] private Image _target;
        [SerializeField] private Image _lowerImage;
        [SerializeField] private RawImage _whiteImage;
        [SerializeField] private float _duration;
        [SerializeField] private Ease _ease = Ease.OutQuart;
        [SerializeField] private float _delay;
        [Header("Completion")]
        [SerializeField] private float _whiteFadeDuration = 0.3f;

        private float targetAmount;
        private Tween _tween;
        private Color _fillBaseColor;
        private Color _lowerBaseColor;
        private bool _completionShown;

        private void Awake()
        {
            _fillBaseColor = _target.color;
            _lowerBaseColor = _lowerImage.color;
        }

        private void OnDisable()
        {
            _tween?.Kill();
        }

        public void SetAmount(float amount)
        {
            targetAmount = amount;
        }

        public void Animate()
        {
            _tween?.Kill();
            ResetVisuals();

            if (targetAmount <= 0f)
                return;

            var fillTween = DOTween.To(() => _target.fillAmount, x => _target.fillAmount = x,
                targetAmount, _duration)
                .SetEase(_ease)
                .SetDelay(_delay);

            var sequence = DOTween.Sequence().Append(fillTween);

            if (targetAmount >= 1f && !_completionShown)
            {
                _completionShown = true;

                sequence.AppendCallback(() =>
                    {
                        _whiteImage.color = Color.white;
                        _whiteImage.enabled = true;

                        _target.color = StatusColors.GetCompleteColor();
                        _lowerImage.color = StatusColors.GetCompleteColor();
                    })
                    .Append(_whiteImage.DOFade(0f, _whiteFadeDuration))
                    .OnKill(() =>
                    {
                        if (!_tween.IsActive())
                            _whiteImage.enabled = false;
                    });
            }

            _tween = sequence;
        }

        private void ResetVisuals()
        {
            if (_completionShown)
            {
                var completed = StatusColors.GetCompleteColor();
                _target.color = completed;
                _lowerImage.color = completed;
            }
            else
            {
                _target.color = _fillBaseColor;
                _lowerImage.color = _lowerBaseColor;
            }

            _whiteImage.color = Color.white;
            _whiteImage.enabled = false;
        }
    }
}
