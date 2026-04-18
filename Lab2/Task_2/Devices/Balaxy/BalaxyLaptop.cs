using Interfaces;

namespace Devices.Balaxy
{
    public class BalaxyLaptop : ILaptop
    {
        public void ShowInfo() => Console.WriteLine("Balaxy Laptop");
    }
}
