using Game.Scripts.UI.Animation;
using UnityEngine;
using YG;
using YG.Utils.LB;

namespace Game.Scripts.UI.LeaderBoard
{
    public class LeaderBoard : Window
    {
        [Header("Зависимости")]
        [SerializeField] private LeaderboardYG _leaderboard;
        [SerializeField] private NumberScaler _numberScaler;

        private int _playersCount;
        private bool _subscribed;

        protected override void Show()
        {
            _transition.Open(_canvasGroup, _rectTransform, _openButton.transform.position, _scaleEase,
                _positionEase, _duration, FinishTransition);

            if (_leaderboard)
            {
                if (!_subscribed)
                {
                    YG2.onGetLeaderboard += OnGetLB;
                    _subscribed = true;
                }

                if (!string.IsNullOrEmpty(_leaderboard.nameLB))
                    YG2.GetLeaderboard(_leaderboard.nameLB);
            }

            if (_numberScaler && _playersCount > 0)
                _numberScaler.Animate(_playersCount);
        }

        private void OnGetLB(LBData board)
        {
            if (string.IsNullOrEmpty(_leaderboard.nameLB) ||
                board.technoName != _leaderboard.nameLB) return;

            var loaded = board.players?.Length ?? 0;
            var myRank = board.currentPlayer?.rank ?? 0;

            _playersCount = Mathf.Max(loaded, myRank);

            if (_numberScaler)
                _numberScaler.Animate(_playersCount);
        }

        protected override void Hide()
        {
            if (!_transition)
            {
                FinishTransition();
                return;
            }

            _transition.Close(
                _canvasGroup,
                _rectTransform,
                FinishTransition
            );
        }
    }
}