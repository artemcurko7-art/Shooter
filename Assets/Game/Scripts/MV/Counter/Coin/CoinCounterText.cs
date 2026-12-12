using Zenject;

namespace Game.Scripts.MV.Counter.Money
{
    public class CoinCounterText : CounterText
    {
        private ICoinCounter _model;
        
        [Inject]
        public void Construct(ICoinCounter model)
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