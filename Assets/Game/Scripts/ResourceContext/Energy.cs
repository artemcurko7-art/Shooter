using Game.Scripts.ResourceContext.AttributeContext;
using Game.Scripts.ResourceContext.Type;

namespace Game.Scripts.ResourceContext
{
    [ResourceType(ResourceType.Energy)]
    public class Energy : Resource
    {
        public Energy(int maxValue)
        {
            MaxValue = maxValue;
        }
        
        public int MaxValue { get; }

        public override void Add(int amount)
        {
            if (Value < MaxValue)
                base.Add(amount);
        }
    }
}