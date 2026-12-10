using Game.Scripts.GameCoreContext.Paused.Type;

namespace Game.Scripts.GameCoreContext.Paused
{
    public static class GamePaused
    {
        public static GamePausedType Type { get; private set; }
        
        public static void Set(GamePausedType type)
        {
            Type = type;
        }
    }
}