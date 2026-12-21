using System;
using System.Collections.Generic;
using Game.Scripts.Configs;
using Game.Scripts.GameWorldContext.Type;
using UnityEngine;

namespace Game.Scripts.GameWorldContext.Data
{
    public class GameWorldData : IGameWorldData
    {
        private const int MaxContexts = 1;
        private const int FirstElement = 0;
        
        private readonly GameWorldConfig[] _configs;
        private readonly Dictionary<GameWorldType, WorldContext> _worlds = new();
        
        public GameWorldData()
        {
            _configs = Resources.LoadAll<GameWorldConfig>("Configs/GameWorld");

            if (_configs.Length > MaxContexts)
                throw new ArgumentOutOfRangeException($"MaxContexts must be less than {MaxContexts}");
            
            Fill();
        }

        public IReadOnlyDictionary<GameWorldType, WorldContext> Worlds => _worlds;
        
        private void Fill()
        {
            var contexts = _configs[FirstElement].Contexts;

            foreach (var context in contexts)
            {
                if (context.Type == GameWorldType.None)
                    throw new InvalidOperationException($"Not type: {context.Type}");

                if (_worlds.ContainsKey(context.Type))
                    throw new InvalidOperationException($"Duplicate type: {context.Type}");

                _worlds.Add(context.Type, context);
            }
        }
    }
}