using System;
using Game.Scripts.ResourceContext.Type;
using Game.Scripts.Service.ResourceContext;
using TMPro;
using UnityEngine;
using Zenject;

namespace Game.Scripts.ResourceContext
{
    public class ResourceText : MonoBehaviour
    {
        [SerializeField] private ResourceType _type;
        [SerializeField] private TMP_Text _valueText;

        private IResourceData _data;
        
        [Inject]
        public void Construct(IResourceData data)
        {
            _data = data;
            
            _data.Resources[_type].ValueChanged += OnValueChanged;
        }

        private void OnDestroy()
        {
            _data.Resources[_type].ValueChanged -= OnValueChanged;
        }

        private void OnValueChanged(int value)
        {
            _valueText.text = value.ToString();
        }
    }
}