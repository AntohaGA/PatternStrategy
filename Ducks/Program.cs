namespace Pattern_Strategy
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Duck duck = new MallardDuck(new SimpleQuack(), new FlyNoWay());
            duck.PerformQuack();
            duck.SetQuackBehavior(new Squeak());
            duck.PerformQuack();
        }
    }
}
