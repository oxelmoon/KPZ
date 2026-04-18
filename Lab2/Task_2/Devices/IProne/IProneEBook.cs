using Interfaces;

namespace Devices.IProne
{
    public class IProneEBook : IEBook
    {
        public void ShowInfo() => Console.WriteLine("IProne EBook");
    }
}
