namespace StrategyPattern.Duck.ConcreteDucks
{
    using StrategyPattern.Duck;
    using StrategyPattern.Duck.FlyBehaviors;
    using StrategyPattern.Duck.QuackBehaviors;
    public class DecoyDuck : Duck
    {
        public DecoyDuck()
            : base(new FlyNoWay(), new MuteQuack())
        {
            
        }

        public override void Display()
        {
            System.Console.WriteLine("I'm a Decoy duck");
        }
    }
}