using Game.Scripts.GameCoreContext.Ended.Display;

namespace Game.Scripts.GameCoreContext.Ended
{
    public class OpenerDisplayGameEnded : GameEndedObserver
    {
        private readonly DisplayGameEnded _display;
        
        public OpenerDisplayGameEnded(DisplayGameEnded display, IGameCore gameCore) : base(gameCore)
        {
            _display = display;
        }

        protected override void OnEnded()
        {
            _display.gameObject.SetActive(true);
        }
    }
}