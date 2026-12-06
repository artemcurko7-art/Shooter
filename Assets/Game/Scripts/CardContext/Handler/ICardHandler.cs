using Game.Scripts.Configs.CardContext;

namespace Game.Scripts.CardContext.Handler
{
    public interface ICardHandler
    {
        public bool CanHandler(CardConfig config);
        public void Apply(CardConfig config, int level);
    }
}