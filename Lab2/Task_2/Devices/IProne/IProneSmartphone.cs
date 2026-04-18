using Interfaces;

namespace Devices.IProne
{
    public class IProneSmartphone : ISmartphone
    {
        public void ShowInfo() => Console.WriteLine("IProne Smartphone");
    }
}
