using Game.Scripts.MV.GameplayLevelContext.Model;
using TMPro;
using UnityEngine;
using Zenject;

namespace Game.Scripts.MV.GameplayLevelContext.View
{
    public class GameplayLevelText : MonoBehaviour
    {
        [SerializeField] private TMP_Text _valueText;

        private IGameplayLevelUpped _model;
        
        [Inject]
        public void Construct(IGameplayLevelUpped model)
        {
            _model = model;
            
            _model.Upped += OnUpped;
        }

        private void OnDestroy()
        {
            _model.Upped -= OnUpped;
        }

        private void OnUpped()
        {
            _valueText.text = $"Lv. {_model.Level}";
        }
    }
}