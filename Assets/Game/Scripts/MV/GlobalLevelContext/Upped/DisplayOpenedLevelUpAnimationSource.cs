using Game.Scripts.MV.GlobalLevelContext.Experience.View;
using Game.Scripts.Service.Subscriber;

namespace Game.Scripts.MV.GlobalLevelContext.Upped
{
    public class DisplayOpenedLevelUpAnimationSource : ISubscriber
    {
        private readonly ILevelUpAnimationSource _source;
        private readonly DisplayLevelUpped _display;
        
        public DisplayOpenedLevelUpAnimationSource(ILevelUpAnimationSource source, DisplayLevelUpped display)
        {
            _source = source;
            _display = display;
        }
        
        public void Subscribe()
        {
            _source.LevelUpAnimationCompleted += OnLevelUpAnimationCompleted;
        }

        public void Unsubscribe()
        {
            _source.LevelUpAnimationCompleted -= OnLevelUpAnimationCompleted;
        }

        private void OnLevelUpAnimationCompleted()
        {
            _display.gameObject.SetActive(true);
        }
    }
}