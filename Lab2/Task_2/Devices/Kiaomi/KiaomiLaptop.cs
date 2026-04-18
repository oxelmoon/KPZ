using Interfaces;

namespace Devices.Kiaomi
{
    public class KiaomiLaptop : ILaptop
    {
        public void ShowInfo() => Console.WriteLine("Kiaomi Laptop");
    }
}
