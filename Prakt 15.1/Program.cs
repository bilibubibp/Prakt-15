using System;

namespace Practice15
{
    public interface IWorkable
    {
        void DoWork();
    }

    public interface IRechargeable
    {
        void Recharge();
    }

    public class Robot : IWorkable, IRechargeable
    {
        public string Name { get; private set; }
        public int Energy { get; private set; }

        public Robot(string name)
        {
            Name = name;
            Energy = 100;
        }

        public void DoWork()
        {
            if (Energy >= 20)
            {
                Energy -= 20;
                Console.WriteLine($"{Name} выполнил работу. Энергия: {Energy}");
            }
            else
            {
                Console.WriteLine($"{Name} не может работать: недостаточно энергии ({Energy})");
            }
        }

        public void Recharge()
        {
            Energy += 50;
            if (Energy > 100) Energy = 100;
            Console.WriteLine($"{Name} зарядился. Энергия: {Energy}");
        }
    }

    class Program
    {
        static void Main()
        {
            Robot robot = new Robot("Робот-1");

            robot.DoWork();
            robot.DoWork();

            robot.Recharge();

            robot.DoWork();

            Console.ReadLine();
        }
    }
}