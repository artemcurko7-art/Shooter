using DG.Tweening;
using Game.Scripts.MV.GameplayLevelContext.Model;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Game.Scripts.MV.GameplayLevelContext.View
{
    public class GameplayLevelBar : MonoBehaviour
    {
        [SerializeField] private Image _filling;
        
        private IGameplayLevel _model;
        
        [Inject]
        public void Construct(IGameplayLevel model)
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
            _filling.DOFillAmount((float)value / _model.MaxValue, 0.3f);
        }
    }
}