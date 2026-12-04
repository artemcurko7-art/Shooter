using Game.Scripts.PlayerContext.Death;
using Game.Scripts.Service.Subscriber;

namespace Game.Scripts.Death.Player
{
    public abstract class PlayerDeath : ISubscriber
    {
        private readonly IDeath _death;
        
        public PlayerDeath(IDeath death)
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