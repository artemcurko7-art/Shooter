using Zenject;

namespace Game.Scripts.MV.Counter.Unit
{
    public class UnitCounterText : CounterText
    {
        private IUnitCounter _model;
        
        [Inject]
        public void Construct(IUnitCounter model)
        {
            _model = model;
            
            _model.ValueChanged += OnValueChanged;
        }

        private void OnDestroy()
        {
            _model.ValueChanged -= OnValueChanged;
        }
    }
}