using Interfaces;

namespace Devices.Balaxy
{
    public class BalaxySmartphone : ISmartphone
    {
        public void ShowInfo() => Console.WriteLine("Balaxy Smartphone");
    }
}
