using Game.Scripts.MV.GlobalLevelContext.Experience.Model;
using UnityEngine;
using Zenject;

namespace Game.Scripts.MV.GlobalLevelContext.Experience.View
{
    public abstract class GlobalLevelExperienceView : MonoBehaviour
    {
        protected const float TransitionDuration = 0.0001f;
        
        [field: SerializeField] protected float FillDuration { get; private set; }
        
        protected IGlobalLevelExperience Model;
        
        [Inject]
        public void Construct(IGlobalLevelExperience model)
        {
            Model = model;
            
            Model.ValueChanged += OnValueChanged;
        }

        private void OnDestroy()
        {
            Model.ValueChanged -= OnValueChanged;
        }

        protected abstract void OnValueChanged(int value, int maxValue);
    }
}