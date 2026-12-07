using Zenject;

namespace Game.Scripts.MV.Counter.Money
{
    public class MoneyCounterText : CounterText
    {
        private IMoneyCounter _model;
        
        [Inject]
        public void Construct(IMoneyCounter model)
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