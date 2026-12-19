using Game.Scripts.MV.GlobalLevelContext.Level.Model;
using TMPro;
using UnityEngine;
using Zenject;

namespace Game.Scripts.MV.GlobalLevelContext.Level.View
{
    public class GlobalLevelText : MonoBehaviour
    {
        [SerializeField] private TMP_Text _valueText;

        private IGlobalLevel _model;
        
        [Inject]
        public void Construct(IGlobalLevel model)
        {
            _model = model;
            
            _model.ValueChanged += OnValueChanged;
            _model.Update();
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