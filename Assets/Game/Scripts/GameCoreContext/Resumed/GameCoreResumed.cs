namespace Game.Scripts.GameCoreContext.Resumed
{
    public abstract class GameCoreResumed
    {
        private readonly IGameCore _gameCore;
        
        public GameCoreResumed(IGameCore gameCore)
        {
            _gameCore = gameCore;
        }
        
        public void Subscribe()
        {
            _gameCore.Resumed += OnResumed;
        }

        public void Unsubscribe()
        {
            _gameCore.Resumed -= OnResumed;
        }
        
        protected abstract void OnResumed();
    }
}