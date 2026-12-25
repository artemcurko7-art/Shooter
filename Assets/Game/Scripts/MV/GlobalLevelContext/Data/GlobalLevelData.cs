using System;
using System.Collections.Generic;
using Game.Scripts.Configs;
using UnityEngine;

namespace Game.Scripts.MV.GlobalLevelContext.Data
{
    public class GlobalLevelData : IGlobalLevelData
    {
        private const int MaxConfigs = 1;
        private const int FirstElement = 0;
        
        private readonly GlobalLevelConfig[] _configs;
        private readonly Dictionary<int, GlobalLevelInfo> _levels = new();
        
        public GlobalLevelData()
        {
            _configs = Resources.LoadAll<GlobalLevelConfig>("Configs/GlobalLevel");

            if (_configs.Length > MaxConfigs)
                throw new ArgumentOutOfRangeException($"MaxConfigs must be less than {MaxConfigs}");
            
            Fill();
        }

        public IReadOnlyDictionary<int, GlobalLevelInfo> Levels => _levels;
        
        private void Fill()
        {
            var levels = _configs[FirstElement].Levels;
            
            for (int i = 0; i < levels.Length; i++)
                _levels.Add(i + 1, levels[i]);
        }
    }
}