using System.Collections.Generic;
using Game.Scripts.Factory;
using Game.Scripts.MV.GlobalLevelContext.Data;
using Game.Scripts.MV.GlobalLevelContext.Level.Model;
using Game.Scripts.ResourceContext;
using Game.Scripts.ResourceContext.Type;
using Game.Scripts.Service.ResourceContext;
using Game.Scripts.Service.Subscriber;
using UnityEngine;

namespace Game.Scripts.MV.GlobalLevelContext.Upped
{
    public class ResourceViewRewardDisplayLevelUpped : ISubscriber
    {
        private readonly IResourceViewData _viewData;
        private readonly IResourceData _data;
        private readonly ResourceViewFactory _factory;
        private readonly IGlobalLevelData _levelData;
        private readonly IGlobalLevel _globalLevel;
        private readonly Transform _container;
        private readonly Dictionary<ResourceType, ResourceView> _views = new();
        private readonly Dictionary<ResourceType, int> _values = new();
        private int count;
        
        public ResourceViewRewardDisplayLevelUpped(
            IResourceViewData viewData,
            IResourceData data,
            ResourceViewFactory factory,
            IGlobalLevelData levelData,
            IGlobalLevel globalLevel,
            Transform container)
        {
            _viewData = viewData;
            _data = data;
            _factory = factory;
            _levelData = levelData;
            _globalLevel = globalLevel;
            _container = container;
        }

        public void Subscribe()
        {
            _globalLevel.ValueChanged += OnValueChanged;
        }

        public void Unsubscribe()
        {
            _globalLevel.ValueChanged -= OnValueChanged;
        }
        
        private void OnValueChanged(int value)
        {
            if (count < 3) // костыль исправить на код ревью
            {
                count++;
                return;
            }
            
            foreach (var resource in _levelData.Levels[value - 1].Resources)
            {
                if (_values.TryAdd(resource.Type, 0))
                {
                    var view = _factory.Create(_viewData.Views[resource.Type], _container, resource.Value);
                    _views.Add(resource.Type, view);
                    _values[resource.Type] += resource.Value;
                }
                else
                {
                    _views[resource.Type].Initialize(_values[resource.Type] + resource.Value);
                }
                
                _data.Resources[resource.Type].Add(resource.Value);
            }
        }
    }
}