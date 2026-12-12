using Game.Scripts.Factory;
using Game.Scripts.MV.Counter.Money;
using Game.Scripts.MV.GameProgressContext;
using Game.Scripts.PlayerContext.Death;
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
        private readonly Transform _container;
        
        public ResourceViewRewardDisplayGameEndedAggregator(
            IResourceViewData viewData,
            IResourceData data,
            ResourceViewFactory factory,
            IResourceEarned earned,
            Transform container,
            ILevelCompletion levelCompletion,
            IDeath death)
            : base(levelCompletion, death)
        {
            _viewData = viewData;
            _data = data;
            _factory = factory;
            _earned = earned;
            _container = container;
        }

        protected override void OnCompleted()
        {
            foreach (var view in _viewData.Views)
            {
                int bonus = 15 + _earned.Resources[view.Key];
                
                _factory.Create(view.Value, _container, bonus);
                _data.Resources[view.Key].Add(bonus);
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