using System;
using Factories;
using Interfaces;

namespace Task_2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Abstract Factory Pattern Demonstration ===\n");

            TestFactory(new IProneFactory(), "IProne");

            Console.WriteLine(new string('-', 40));

           
            TestFactory(new KiaomiFactory(), "Kiaomi");

            Console.WriteLine(new string('-', 40));

            
            TestFactory(new BalaxyFactory(), "Balaxy");

            Console.WriteLine("\n=== End of Demonstration ===");
        }

        static void TestFactory(ITechFactory factory, string brandName)
        {
            Console.WriteLine($"Creating devices for brand: {brandName}");

            ILaptop laptop = factory.CreateLaptop();
            INetbook netbook = factory.CreateNetbook();
            IEBook ebook = factory.CreateEBook();
            ISmartphone smartphone = factory.CreateSmartphone();

            Console.WriteLine("\nCreated Devices:");
            laptop.ShowInfo();
            netbook.ShowInfo();
            ebook.ShowInfo();
            smartphone.ShowInfo();
            Console.WriteLine();
        }
    }
}
