using Interfaces;

namespace Devices.Balaxy
{
    public class BalaxyEBook : IEBook
    {
        public void ShowInfo() => Console.WriteLine("Balaxy EBook");
    }
}
