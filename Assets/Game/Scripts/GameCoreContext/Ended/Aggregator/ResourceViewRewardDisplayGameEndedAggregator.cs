using Game.Scripts.Factory;
using Game.Scripts.MV.Counter.Money;
using Game.Scripts.MV.GameProgressContext;
using Game.Scripts.PlayerContext.Death;
using Game.Scripts.ResourceContext.Type;
using Game.Scripts.Service.ResourceContext;
using UnityEngine;

namespace Game.Scripts.GameCoreContext.Ended.Aggregator
{
    public class ResourceViewRewardDisplayGameEndedAggregator : GameEndedAggregator
    {
        private readonly IResourceViewData _data;
        private readonly ResourceViewFactory _factory;
        private readonly IMoneyCounter _moneyCounter;
        private readonly Transform _container;
        
        public ResourceViewRewardDisplayGameEndedAggregator(
            IResourceViewData data,
            ResourceViewFactory factory,
            IMoneyCounter moneyCounter,
            Transform container,
            ILevelCompletion levelCompletion,
            IDeath death)
            : base(levelCompletion, death)
        {
            _data = data;
            _factory = factory;
            _moneyCounter = moneyCounter;
            _container = container;
        }

        protected override void OnCompleted()
        {
            foreach (var view in _data.Views)
            {
                if (view.Key == ResourceType.Coin)
                {
                    _factory.Create(view.Value, _container, 15 + _moneyCounter.Value);
                    continue;
                }
                
                _factory.Create(view.Value, _container,  25);
            }
        }

        protected override void OnDead()
        {
            _factory.Create(_data.Views[ResourceType.Coin], _container, _moneyCounter.Value);
        }
    }
}