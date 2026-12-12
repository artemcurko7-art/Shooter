using Game.Scripts.MV.Counter.Money;
using Game.Scripts.MV.Counter.Unit;
using Game.Scripts.Service.UnitContext;

namespace Game.Scripts.UnitContext.Death
{
    public class CounterUnitDeath : UnitDeathObserver
    {
        private readonly CoinCounter _coin;
        private readonly UnitCounter _unit;
        
        public CounterUnitDeath(CoinCounter coin, UnitCounter unit, IUnitService unitService) : base(unitService)
        {
            _coin = coin;
            _unit = unit;
        }

        protected override void OnDead(Unit unit)
        {
            _coin.Increase();
            _unit.Increase();
        }
    }
}