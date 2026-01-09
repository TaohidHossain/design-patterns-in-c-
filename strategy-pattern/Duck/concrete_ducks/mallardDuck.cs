namespace StrategyPattern.Duck.ConcreteDucks
{
    using StrategyPattern.Duck;
    using StrategyPattern.Duck.FlyBehaviors;
    using StrategyPattern.Duck.QuackBehaviors;
    public class MallardDuck : Duck
    {
        public MallardDuck()
            : base( new FlyWithWings(), new QuackSound())
        {
            
        }

        public override void Display()
        {
            System.Console.WriteLine("I'm a real Mallard duck");
        }
    }
}