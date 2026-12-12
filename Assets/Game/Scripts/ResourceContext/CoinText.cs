using TMPro;
using UnityEngine;
using Zenject;

namespace Game.Scripts.ResourceContext
{
    public class CoinText : MonoBehaviour
    {
        [SerializeField] private TMP_Text _valueText;

        private ICoin _model;
        
        [Inject]
        public void Construct(ICoin model)
        {
            _model = model;
            
            _model.ValueChanged += OnValueChanged;
        }

        private void OnDestroy()
        {
            _model.ValueChanged -= OnValueChanged;
        }

        private void OnValueChanged(int value)
        {
            _valueText.text = value.ToString();
        }
    }
}