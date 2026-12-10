using Game.Scripts.MV.GameProgressContext;
using Game.Scripts.Service.Subscriber;
using UnityEngine;

namespace Game.Scripts.GameCoreContext.Ended
{
    public class LevelCompletionGameCoreEnded : ISubscriber
    {
        private readonly ILevelCompletion _levelCompletion;
        private readonly GameCore _gameCore;
        
        public LevelCompletionGameCoreEnded(ILevelCompletion levelCompletion, GameCore gameCore)
        {
            _levelCompletion = levelCompletion;
            _gameCore = gameCore;
        }
        
        public void Subscribe()
        {
            _levelCompletion.LevelCompleted += _gameCore.OnEnded;
        }

        public void Unsubscribe()
        {
            _levelCompletion.LevelCompleted -= _gameCore.OnEnded;
        }
    }
}