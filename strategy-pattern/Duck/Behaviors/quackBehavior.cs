namespace StrategyPattern.Duck.QuackBehaviors
{
    public interface IQuackBehavior
    {
        void Quack();
    }

    public class QuackSound : IQuackBehavior
    {
        public void Quack()
        {
            System.Console.WriteLine("Quack");
        }
    }

    public class Squeak : IQuackBehavior
    {
        public void Quack()
        {
            System.Console.WriteLine("Squeak");
        }
    }

    public class MuteQuack : IQuackBehavior
    {
        public void Quack()
        {
            System.Console.WriteLine("<< Silence >>");
        }
    }
}