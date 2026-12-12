using Game.Scripts.MV.GameProgressContext;
using Game.Scripts.Service.Subscriber;
using UnityEngine;

namespace Game.Scripts.GameCoreContext.Ended
{
    public class LevelCompletionGameEnded : ISubscriber
    {
        private readonly ILevelCompletion _levelCompletion;
        private readonly GameCore _gameCore;
        
        public LevelCompletionGameEnded(ILevelCompletion levelCompletion, GameCore gameCore)
        {
            _levelCompletion = levelCompletion;
            _gameCore = gameCore;
        }
        
        public void Subscribe()
        {
            _levelCompletion.Completed += _gameCore.OnEnded;
        }

        public void Unsubscribe()
        {
            _levelCompletion.Completed -= _gameCore.OnEnded;
        }
    }
}