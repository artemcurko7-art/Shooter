namespace Game.Scripts.MV.Counter.Money
{
    public interface ICoinCounter : ICounter
    {
        public int Value { get; }
    }
}