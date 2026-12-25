using Game.Scripts.MV.GlobalLevelContext.Experience.View;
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
        private ILevelUpAnimationSource _source;
        private int _value;
        private int _count;
        
        [Inject]
        public void Construct(IGlobalLevel model, ILevelUpAnimationSource source)
        {
            _model = model;
            _source = source;
            
            _model.ValueChanged += OnValueChanged;
            _source.LevelUpAnimationCompleted += OnLevelUpAnimationCompleted;
            _model.Update();
        }

        private void OnDestroy()
        {
            _model.ValueChanged -= OnValueChanged;
            _source.LevelUpAnimationCompleted -= OnLevelUpAnimationCompleted;
        }

        private void OnValueChanged(int value)
        {
            if (_count < 1) // костыль исправить на код ревью
            {
                _valueText.text = value.ToString();
                _count++;
                return;
            }

            _value = value;
        }

        private void OnLevelUpAnimationCompleted()
        {
            _valueText.text = _value.ToString();
        }
    }
}