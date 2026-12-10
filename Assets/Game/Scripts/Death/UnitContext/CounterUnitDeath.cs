using Game.Scripts.MV.Counter.Money;
using Game.Scripts.MV.Counter.Unit;
using Game.Scripts.Service.UnitContext;
using Game.Scripts.UnitContext;

namespace Game.Scripts.Death.UnitContext
{
    public class CounterUnitDeath : UnitDeathObserver
    {
        private readonly MoneyCounter _money;
        private readonly UnitCounter _unit;
        
        public CounterUnitDeath(MoneyCounter money, UnitCounter unit, IUnitService unitService) : base(unitService)
        {
            _money = money;
            _unit = unit;
        }

        protected override void OnDead(Unit unit)
        {
            _money.Increase();
            _unit.Increase();
        }
    }
}