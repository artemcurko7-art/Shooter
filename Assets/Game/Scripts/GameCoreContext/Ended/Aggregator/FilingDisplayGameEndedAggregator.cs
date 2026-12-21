using Game.Scripts.GameCoreContext.Ended.Display;
using Game.Scripts.GameWorldContext;
using Game.Scripts.MV.GameProgressContext;
using Game.Scripts.PlayerContext.Death;

namespace Game.Scripts.GameCoreContext.Ended.Aggregator
{
    public class FilingDisplayGameEndedAggregator : GameEndedAggregator
    {
        private readonly GameWorld _gameWorld;
        private readonly DisplayGameEnded _display;
        private readonly DisplayTitleContextGameEnded _context;
        
        public FilingDisplayGameEndedAggregator(
            GameWorld gameWorld,
            DisplayGameEnded display,
            DisplayTitleContextGameEnded context,
            ILevelCompletion levelCompletion,
            IDeath death)
            : base(levelCompletion, death)
        {
            _gameWorld = gameWorld;
            _display = display;
            _context = context;
        }

        protected override void OnCompleted()
        {
            _display.Initialize(_context.VictoryEnglish, _gameWorld.Context.DisplayBackgroundContext.Victory, "Forest", 12, null); // поставить нормальные параметры
        }

        protected override void OnDead()
        {
            _display.Initialize(_context.DefeatEnglish, _gameWorld.Context.DisplayBackgroundContext.Defeat, "Forest", 12, null); // поставить нормальные параметры
        }
    }
}