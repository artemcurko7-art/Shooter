using Game.Scripts.MV.Counter.GlobalLevel;
using Game.Scripts.MV.GlobalLevelContext.Data;
using Game.Scripts.MV.GlobalLevelContext.Experience.Model;

namespace Game.Scripts.GameCoreContext.Ended
{
    public class GlobalLevelResolverGameEnded : GameEndedObserver // добавить в level completion
    {
        private readonly IGlobalLevelData _data;
        private readonly GlobalLevelExperience _experience;
        private readonly IGlobalLevelCounter _counter;
        
        public GlobalLevelResolverGameEnded(
            IGlobalLevelData data,
            GlobalLevelExperience experience,
            IGlobalLevelCounter counter,
            IGameCore gameCore)
            : base(gameCore)
        {
            _data = data;
            _experience = experience;
            _counter = counter;
        }

        protected override void OnEnded()
        {
            //_experience.Add(_counter.Value);
            _experience.Add(1350);
        }
    }
}