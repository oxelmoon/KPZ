using Interfaces;

namespace Devices.Kiaomi
{
    public class KiaomiSmartphone : ISmartphone
    {
        public void ShowInfo() => Console.WriteLine("Kiaomi Smartphone");
    }
}
