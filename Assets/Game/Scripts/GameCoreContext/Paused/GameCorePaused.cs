using Game.Scripts.Service.Subscriber;

namespace Game.Scripts.GameCoreContext.Paused
{
    public abstract class GameCorePaused : ISubscriber
    {
        private readonly IGameCore _gameCore;
        
        public GameCorePaused(IGameCore gameCore)
        {
            _gameCore = gameCore;
        }
        
        public void Subscribe()
        {
            _gameCore.Paused += OnPaused;
        }

        public void Unsubscribe()
        {
            _gameCore.Paused -= OnPaused;
        }
        
        protected abstract void OnPaused();
    }
}