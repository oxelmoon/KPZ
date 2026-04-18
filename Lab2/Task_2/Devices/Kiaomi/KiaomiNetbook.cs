using Interfaces;

namespace Devices.Kiaomi
{
    public class KiaomiNetbook : INetbook
    {
        public void ShowInfo() => Console.WriteLine("Kiaomi Netbook");
    }
}
