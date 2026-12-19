using Game.Scripts.MV.Counter.GlobalLevel;
using Game.Scripts.MV.Counter.Money;
using Game.Scripts.MV.Counter.Unit;
using Game.Scripts.Service.UnitContext;

namespace Game.Scripts.UnitContext.Death
{
    public class CounterUnitDeath : UnitDeathObserver
    {
        private readonly CoinCounter _coin;
        private readonly UnitCounter _unit;
        private readonly GlobalLevelCounter _level;
        
        public CounterUnitDeath(CoinCounter coin, UnitCounter unit, GlobalLevelCounter level, IUnitService unitService) : base(unitService)
        {
            _coin = coin;
            _unit = unit;
            _level = level;
        }

        protected override void OnDead(Unit unit)
        {
            _coin.Add(3);
            _unit.Add(1);
            _level.Add(155);
        }
    }
}