using Game.Scripts.MV.GameProgressContext;
using Game.Scripts.PlayerContext.Death;
using Game.Scripts.Service.Subscriber;

namespace Game.Scripts.GameCoreContext.Ended.Aggregator
{
    public abstract class GameEndedAggregator : ISubscriber
    {
        private readonly ILevelCompletion _levelCompletion;
        private readonly IDeath _death;

        public GameEndedAggregator(ILevelCompletion levelCompletion, IDeath death)
        {
            _levelCompletion = levelCompletion;
            _death = death;
        }
        
        public void Subscribe()
        {
            _levelCompletion.Completed += OnCompleted;
            _death.Dead += OnDead;
        }

        public void Unsubscribe()
        {
            _levelCompletion.Completed -= OnCompleted;
            _death.Dead -= OnDead;
        }

        protected abstract void OnCompleted();
        protected abstract void OnDead();
    }
}