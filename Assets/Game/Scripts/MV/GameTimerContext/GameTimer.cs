using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.GameCoreContext.Paused;
using Game.Scripts.GameCoreContext.Paused.Type;
using Game.Scripts.Service.Subscriber;
using UnityEngine;

namespace Game.Scripts.MV.GameTimerContext
{
    public class GameTimer : IGameTimer, ISubscriber
    {
        private const int Second = 1;
        
        private CancellationTokenSource _cancellationTokenSource;
        private int _value;
        
        public event Action<string> OnValueChanged;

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
                await UniTask.Delay(TimeSpan.FromSeconds(Second), cancellationToken: token);

                if (GamePaused.Type == GamePausedType.Pause)
                    continue;
                
                if (token.IsCancellationRequested)
                    return;
                
                _value++;

                int minutes = _value / 60;
                int seconds = _value % 60;
            
                string formattedTime = $"{minutes:D2}:{seconds:D2}";
                OnValueChanged?.Invoke(formattedTime);
            }
        }
    }
}