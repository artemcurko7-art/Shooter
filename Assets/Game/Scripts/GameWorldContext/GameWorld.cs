using Game.Scripts.Configs;

namespace Game.Scripts.GameWorldContext
{
    public class GameWorld
    {
        public GameWorld(WorldContext context)
        {
            Context = context;
        }
        
        public WorldContext Context { get; }
    }
}