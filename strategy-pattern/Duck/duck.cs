namespace StrategyPattern.Duck
{
    using StrategyPattern.Duck.FlyBehaviors;
    using StrategyPattern.Duck.QuackBehaviors;
    public abstract class Duck
    {   
        public IFlyBehavior FlyBehavior { get; set; }
        public IQuackBehavior QuackBehavior { get; set; }

        protected Duck (IFlyBehavior flyBehavior, IQuackBehavior quackBehavior)
        {
            FlyBehavior = flyBehavior;
            QuackBehavior = quackBehavior;
        }


        public abstract void Display();

        public void PerformFly()
        {
            FlyBehavior.Fly();
        }

        public void PerformQuack()
        {
            QuackBehavior.Quack();
        }

        public void Swim()
        {
            System.Console.WriteLine("All ducks float, even decoys!");
        }
    }
}