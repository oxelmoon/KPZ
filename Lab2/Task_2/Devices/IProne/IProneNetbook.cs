using Interfaces;

namespace Devices.IProne
{
    public class IProneNetbook : INetbook
    {
        public void ShowInfo() => Console.WriteLine("IProne Netbook");
    }
}
