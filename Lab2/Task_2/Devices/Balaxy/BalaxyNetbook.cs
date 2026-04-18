using Interfaces;

namespace Devices.Balaxy
{
    public class BalaxyNetbook : INetbook
    {
        public void ShowInfo() => Console.WriteLine("Balaxy Netbook");
    }
}
