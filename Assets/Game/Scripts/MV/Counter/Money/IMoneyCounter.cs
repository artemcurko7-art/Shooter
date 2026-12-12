namespace Game.Scripts.MV.Counter.Money
{
    public interface IMoneyCounter : ICounter
    {
        public int Value { get; }
    }
}