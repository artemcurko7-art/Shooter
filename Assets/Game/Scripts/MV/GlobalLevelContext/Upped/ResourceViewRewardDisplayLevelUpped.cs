using System.Collections.Generic;
using Game.Scripts.Factory;
using Game.Scripts.MV.GlobalLevelContext.Data;
using Game.Scripts.MV.GlobalLevelContext.Level.Model;
using Game.Scripts.ResourceContext;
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
        private readonly List<ResourceView> _views = new();
        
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
            foreach (var resource in _levelData.Levels[value - 2].Resources) // временно value - 2 заменить
            {
                int bonus = resource.Value;
                
                _factory.Create(_viewData.Views[resource.Type], _container, bonus);
                _data.Resources[resource.Type].Add(bonus);
            }
        }
    }
}