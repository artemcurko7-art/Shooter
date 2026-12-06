using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.LootItemContext;
using Game.Scripts.MV.GameplayLevelContext.Model;
using Game.Scripts.MV.StatContext;
using Game.Scripts.Service.Subscriber;
using UnityEngine;

namespace Game.Scripts.PlayerContext
{
    public class LootItemCollector : ISubscriber
    {
        private readonly IMagnetStat _magnet;
        private readonly GameplayLevel _gameplayLevel;
        private readonly LayerMask _layerMask;
        private readonly Transform _transform;
        private readonly Collider[] _colliders = new Collider[128];
        private CancellationTokenSource _cancellationTokenSource;

        public LootItemCollector(IMagnetStat magnet, GameplayLevel gameplayLevel, LayerMask layerMask, Transform transform)
        {
            _magnet = magnet;
            _gameplayLevel = gameplayLevel;
            _transform = transform;
            _layerMask = layerMask;
        }
        
        public void Subscribe()
        {
            _cancellationTokenSource = new CancellationTokenSource();
            StartAsync(_cancellationTokenSource.Token).Forget();
        }

        public void Unsubscribe()
        {
            _cancellationTokenSource.Cancel();
        }
        
        private async UniTaskVoid StartAsync(CancellationToken token)
        {
            while (token.IsCancellationRequested == false)
            {
                await UniTask.Delay(TimeSpan.FromSeconds(0.1f), cancellationToken: token);
        
                if (token.IsCancellationRequested)
                    return;
                
                int hitCount = Physics.OverlapSphereNonAlloc(_transform.position, _magnet.Value, _colliders, _layerMask);

                for (int i = 0; i < hitCount; i++)
                {
                    if (_colliders[i].TryGetComponent(out LootItem lootItem))
                    {
                        lootItem.OnReleased();
                        _gameplayLevel.Add(lootItem.Value);
                    }
                }
            }
        }
    }
}