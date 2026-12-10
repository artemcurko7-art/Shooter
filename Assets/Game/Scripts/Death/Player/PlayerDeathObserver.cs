using Game.Scripts.PlayerContext.Death;
using Game.Scripts.Service.Subscriber;

namespace Game.Scripts.Death.Player
{
    public abstract class PlayerDeathObserver : ISubscriber
    {
        private readonly IDeath _death;
        
        public PlayerDeathObserver(IDeath death)
        {
            _death = death;
        }
        
        public void Subscribe()
        {
            _death.Dead += OnDead;
        }

        public void Unsubscribe()
        {
            _death.Dead -= OnDead;
        }
        
        protected abstract void OnDead();
    }
}