namespace StrategyPattern.Duck.FlyBehaviors
{
        public interface IFlyBehavior
    {
        void Fly();
    }

    public class FlyWithWings : IFlyBehavior
    {
        public void Fly()
        {
            System.Console.WriteLine("I'm flying with wings!");
        }
    }

    public class FlyNoWay : IFlyBehavior
    {
        public void Fly()
        {
            System.Console.WriteLine("I can't fly.");
        }
    }

    public class FlyRocketPowered : IFlyBehavior
    {
        public void Fly()
        {
            System.Console.WriteLine("I'm flying with a rocket!");
        }
    }
}