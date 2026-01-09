// See https://aka.ms/new-console-template for more information
using StrategyPattern.Duck;
using StrategyPattern.Duck.ConcreteDucks;
using StrategyPattern.Duck.FlyBehaviors;

class Program
{
    static void Main(string[] args)
    {
        Duck mallard = new MallardDuck();
        mallard.Display();
        mallard.PerformFly();
        mallard.PerformQuack();
        Console.WriteLine();

        Duck model = new ModelDuck();
        model.Display();
        model.PerformFly();
        model.PerformQuack();
        model.FlyBehavior = new FlyRocketPowered();
        model.PerformFly();
        Console.WriteLine();

        Duck decoy = new DecoyDuck();
        decoy.Display();
        decoy.PerformFly();
        decoy.PerformQuack();
        Console.WriteLine();
    }
}