using Game.Scripts.UI.TabContext;

namespace Game.Scripts.GameCoreContext.Ended
{
    public class OpenerDisplayGameCoreEnded : GameCoreEndedObserver
    {
        private readonly DisplayGameCoreEnded _display;
        
        public OpenerDisplayGameCoreEnded(DisplayGameCoreEnded display, IGameCore gameCore) : base(gameCore)
        {
            _display = display;
        }

        protected override void OnEnded()
        {
            _display.gameObject.SetActive(true);
            //_display.Initialize();
        }
    }
}