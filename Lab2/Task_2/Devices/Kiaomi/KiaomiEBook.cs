using Interfaces;

namespace Devices.Kiaomi
{
    public class KiaomiEBook : IEBook
    {
        public void ShowInfo() => Console.WriteLine("Kiaomi EBook");
    }
}
