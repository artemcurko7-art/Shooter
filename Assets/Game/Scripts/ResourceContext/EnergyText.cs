using TMPro;
using UnityEngine;
using Zenject;

namespace Game.Scripts.ResourceContext
{
    public class EnergyText : MonoBehaviour
    {
        [SerializeField] private TMP_Text _valueText;
        [SerializeField] private TMP_Text _maxValueText;

        private IEnergy _model;
        
        [Inject]
        public void Construct(IEnergy model)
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
            _maxValueText.text = _model.MaxValue.ToString();
        }
    }
}