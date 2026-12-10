using Game.Scripts.PlayerContext.Death;
using Game.Scripts.Service.Subscriber;

namespace Game.Scripts.GameCoreContext.Ended
{
    public class PlayerDeathGameCoreEnded : ISubscriber
    {
        private readonly IDeath _death;
        private readonly GameCore _gameCore;
        
        public PlayerDeathGameCoreEnded(IDeath death, GameCore gameCore)
        {
            _death = death;
            _gameCore = gameCore;
        }
        
        public void Subscribe()
        {
            _death.Dead += _gameCore.OnEnded;
        }

        public void Unsubscribe()
        {
            _death.Dead -= _gameCore.OnEnded;
        }
    }
}