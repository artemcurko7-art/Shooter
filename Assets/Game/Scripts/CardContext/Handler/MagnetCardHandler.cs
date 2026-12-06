using Game.Scripts.Configs.CardContext;
using Game.Scripts.MV.StatContext;

namespace Game.Scripts.CardContext.Handler
{
    public class MagnetCardHandler : ICardHandler
    {
        private readonly MagnetStat _stat;
        
        public MagnetCardHandler(MagnetStat stat)
        {
            _stat = stat;
        }
        
        public bool CanHandler(CardConfig config)
        {
            return config is MagnetCardConfig;
        }

        public void Apply(CardConfig config, int level)
        {
            var magnetConfig = config as MagnetCardConfig;
            
            _stat.Increase(magnetConfig.Value);
        }
    }
}