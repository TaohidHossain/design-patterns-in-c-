namespace StrategyPattern.Duck.ConcreteDucks
{
    using StrategyPattern.Duck;
    using StrategyPattern.Duck.FlyBehaviors;
    using StrategyPattern.Duck.QuackBehaviors;
    public class ModelDuck : Duck
    {
        public ModelDuck()
            : base( new FlyNoWay(), new Squeak())
        {
            
        }

        public override void Display()
        {
            System.Console.WriteLine("I'm a Model duck");
        }
    }
}