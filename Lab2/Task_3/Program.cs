using System;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Singleton Pattern Demonstration ===");

        Parallel.For(0, 5, i =>
        {
            var auth = Authenticator.Instance;
            auth.Authenticate($"User_{i}");
        });

        Console.WriteLine("=== End of Demonstration ===");
    }
}
