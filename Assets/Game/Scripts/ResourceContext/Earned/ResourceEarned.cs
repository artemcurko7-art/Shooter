using System;
using System.Collections.Generic;
using Game.Scripts.MV.Counter.Money;
using Game.Scripts.ResourceContext.Type;
using Game.Scripts.Service.Subscriber;

namespace Game.Scripts.ResourceContext.Earned
{
    public class ResourceEarned : IResourceEarned, ISubscriber
    {
        private readonly ICoinCounter _coinCounter;
        private readonly Dictionary<ResourceType, int> _resources = new();
        
        public ResourceEarned(ICoinCounter coinCounter)
        {
            _coinCounter = coinCounter;
            
            Fill();
        }
        
        public IReadOnlyDictionary<ResourceType, int> Resources => _resources;
        
        public void Subscribe()
        {
            _coinCounter.ValueChanged += OnMoneyValueChanged;
        }

        public void Unsubscribe()
        {
            _coinCounter.ValueChanged -= OnMoneyValueChanged;
        }

        private void OnMoneyValueChanged(int value)
        {
            _resources[ResourceType.Coin] += value;
        }
        
        private void Fill()
        {
            foreach (var type in Enum.GetValues(typeof(ResourceType)))
            {
                var concreteType = (ResourceType)type;

                if (concreteType == ResourceType.None)
                    continue;
                
                _resources.Add(concreteType, 0);
            }
        }
    }
}