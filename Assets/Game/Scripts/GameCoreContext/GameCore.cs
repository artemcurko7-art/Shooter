using System;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace Game.Scripts.GameCoreContext
{
    public class GameCore : IGameCore
    {
        private const int Cooldown = 1;
        
        private CancellationTokenSource _cancellationTokenSource;
        
        public event Action Paused;
        public event Action Resumed;
        public event Action Ended;

        public void OnPaused()
        {
            Paused?.Invoke();
        }

        public void OnResumed()
        {
            Resumed?.Invoke();
        }

        public void OnEnded()
        {
            _cancellationTokenSource = new CancellationTokenSource();
            
            StartAsync(_cancellationTokenSource.Token).Forget();
        }
        
        private async UniTaskVoid StartAsync(CancellationToken token)
        {
            await UniTask.Delay(TimeSpan.FromSeconds(Cooldown), cancellationToken: token);
        
            if (token.IsCancellationRequested)
                return;
            
            Ended?.Invoke();
            
            _cancellationTokenSource.Cancel();
        }
    }
}