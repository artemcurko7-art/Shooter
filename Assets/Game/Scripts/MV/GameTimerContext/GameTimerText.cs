using System;
using TMPro;
using UnityEngine;
using Zenject;

namespace Game.Scripts.MV.GameTimerContext
{
    public class GameTimerText : MonoBehaviour
    {
        [SerializeField] private TMP_Text _text;
        
        private IGameTimer _model;
        
        [Inject]
        public void Construct(IGameTimer model)
        {
            _model = model;
            
            _model.OnValueChanged += OnValueChanged;
        }

        private void OnDestroy()
        {
            _model.OnValueChanged -= OnValueChanged;
        }

        private void OnValueChanged(string formattedTime)
        {
            _text.text = formattedTime;
        }
    }
}