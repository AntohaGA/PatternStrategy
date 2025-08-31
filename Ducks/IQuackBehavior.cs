using System;

namespace Pattern_Strategy
{
    public interface IQuackBehavior
    {
        void Quack();
    }

    public class SimpleQuack : IQuackBehavior
    {
        public void Quack()
        {
            Console.WriteLine("Кря кря");
        }
    }

    public class Squeak : IQuackBehavior
    {
        public void Quack()
        {
            Console.WriteLine("Сквииии");
        }
    }
}
