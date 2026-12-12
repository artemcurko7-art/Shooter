using Game.Scripts.GameCoreContext.Paused;
using Game.Scripts.GameCoreContext.Paused.Type;

namespace Game.Scripts.GameCoreContext.Ended
{
    public class PausedGameEnded : GameEndedObserver
    {
        public PausedGameEnded(IGameCore gameCore) : base(gameCore) { }

        protected override void OnEnded()
        {
            GamePaused.Set(GamePausedType.Pause);
        }
    }
}