using System.Collections.Generic;
using Game.Scripts.Factory;
using Game.Scripts.GameWorldContext;
using Game.Scripts.MV.Counter.Money;
using Game.Scripts.MV.GameProgressContext;
using Game.Scripts.PlayerContext.Death;
using Game.Scripts.ResourceContext;
using Game.Scripts.ResourceContext.Earned;
using Game.Scripts.ResourceContext.Type;
using Game.Scripts.Service.ResourceContext;
using UnityEngine;

namespace Game.Scripts.GameCoreContext.Ended.Aggregator
{
    public class ResourceViewRewardDisplayGameEndedAggregator : GameEndedAggregator
    {
        private readonly IResourceViewData _viewData;
        private readonly IResourceData _data;
        private readonly ResourceViewFactory _factory;
        private readonly IResourceEarned _earned;
        private readonly ResourceInfo[] _resources;
        private readonly Transform _container;
        
        public ResourceViewRewardDisplayGameEndedAggregator(
            IResourceViewData viewData,
            IResourceData data,
            ResourceViewFactory factory,
            IResourceEarned earned,
            GameWorld gameWorld,
            Transform container,
            ILevelCompletion levelCompletion,
            IDeath death)
            : base(levelCompletion, death)
        {
            _viewData = viewData;
            _data = data;
            _factory = factory;
            _earned = earned;
            _resources = gameWorld.Context.Resources;
            _container = container;
        }

        protected override void OnCompleted()
        {
            foreach (var resource in _resources)
            {
                int bonus = resource.Value + _earned.Resources[resource.Type];
                
                _factory.Create(_viewData.Views[resource.Type], _container, bonus);
                _data.Resources[resource.Type].Add(bonus);
            }
        }

        protected override void OnDead()
        {
            var type = ResourceType.Coin;
            
            _factory.Create(_viewData.Views[type], _container, _earned.Resources[type]);
            _data.Resources[type].Add(_earned.Resources[type]);
        }
    }
}