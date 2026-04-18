using Interfaces;

namespace Devices.IProne
{
    public class IProneLaptop : ILaptop
    {
        public void ShowInfo() => Console.WriteLine("IProne Laptop");
    }
}
