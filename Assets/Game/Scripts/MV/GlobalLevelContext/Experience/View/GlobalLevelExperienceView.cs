using Game.Scripts.MV.GlobalLevelContext.Experience.Model;
using UnityEngine;
using Zenject;

namespace Game.Scripts.MV.GlobalLevelContext.Experience.View
{
    public abstract class GlobalLevelExperienceView : MonoBehaviour
    {
        protected const float TransitionDuration = 0.0001f;
        
        [field: SerializeField] protected float FillDuration { get; private set; }

        private IGlobalLevelExperience _model;
        
        [Inject]
        public void Construct(IGlobalLevelExperience model)
        {
            _model = model;
            
            _model.ValueChanged += OnValueChanged;
        }

        private void OnDestroy()
        {
            _model.ValueChanged -= OnValueChanged;
        }

        protected abstract void OnValueChanged(int value, int maxValue);
    }
}