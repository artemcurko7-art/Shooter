using Game.Scripts.Service.Subscriber;

namespace Game.Scripts.GameCoreContext.Ended
{
    public abstract class GameCoreEndedObserver : ISubscriber
    {
        private readonly IGameCore _gameCore;
        
        public GameCoreEndedObserver(IGameCore gameCore)
        {
            _gameCore = gameCore;
        }
        
        public void Subscribe()
        {
            _gameCore.Ended += OnEnded;
        }

        public void Unsubscribe()
        {
            _gameCore.Ended -= OnEnded;
        }
        
        protected abstract void OnEnded();
    }
}