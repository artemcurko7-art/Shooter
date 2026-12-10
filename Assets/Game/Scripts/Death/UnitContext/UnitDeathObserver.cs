using System.Collections.Generic;
using Game.Scripts.Service.Subscriber;
using Game.Scripts.Service.UnitContext;
using Game.Scripts.UnitContext;

namespace Game.Scripts.Death.UnitContext
{
    public abstract class UnitDeathObserver : ISubscriber
    {
        private readonly IUnitService _unitService;
        private readonly List<Unit> _listeners = new();

        public UnitDeathObserver(IUnitService unitService)
        {
            _unitService = unitService;
        }

        public void Subscribe()
        {
            _unitService.Added += OnAdded;
        }

        public void Unsubscribe()
        {
            _unitService.Added -= OnAdded;
            
            foreach (var listener in _listeners)
                listener.Dead -= OnDead;
            
            _listeners.Clear();
        }

        protected abstract void OnDead(Unit unit);
        
        private void OnAdded(Unit unit)
        {
            unit.Dead += OnDead;
            _listeners.Add(unit);
        }
    }
}