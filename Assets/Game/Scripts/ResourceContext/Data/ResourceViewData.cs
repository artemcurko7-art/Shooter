using System;
using System.Collections.Generic;
using Game.Scripts.Configs;
using Game.Scripts.ResourceContext.Type;
using UnityEngine;

namespace Game.Scripts.Service.ResourceContext
{
    public class ResourceViewData : IResourceViewData
    {
        private readonly ResourceViewConfig[] _configs;
        private readonly Dictionary<ResourceType, ResourceViewConfig> _views = new();
        
        public ResourceViewData()
        {
            _configs = Resources.LoadAll<ResourceViewConfig>("Configs/ResourceView");
            
            Fill();
        }
        
        public IReadOnlyDictionary<ResourceType, ResourceViewConfig> Views => _views;

        private void Fill()
        {
            foreach (var config in _configs)
            {
                if (config.Type == ResourceType.None)
                    throw new InvalidOperationException($"Not type: {config.Type}");
            
                if (_views.ContainsKey(config.Type))
                    throw new InvalidOperationException($"Duplicate type: {config.Type}");
                
                _views.Add(config.Type, config);
            }
        }
    }
}