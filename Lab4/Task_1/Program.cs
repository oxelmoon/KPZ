using System;
using System.Threading;

class Program
{
    static void Main()
    {
   
        var billing = new BillingHandler();
        var technical = new TechnicalHandler();
        var account = new AccountHandler();
        var general = new GeneralHandler();

        billing.SetNext(technical);
        technical.SetNext(account);
        account.SetNext(general);

        bool handled = false;

        while (!handled)
        {
            Console.WriteLine("\n Ласкаво просимо до служби пiдтримки. Оберiть варiант:");
            Console.WriteLine("1 - Питання з бiлiнгу");
            Console.WriteLine("2 - Технiчна проблема");
            Console.WriteLine("3 - Питання облiкового запису");
            Console.WriteLine("4 - Загальнi питання");
            Console.Write("Ваш вибiр: ");
            string choice = Console.ReadLine();

            handled = billing.Handle(choice);

            if (!handled)
            {
                Console.WriteLine("Невiрний вибiр. Спробуйте ще раз.");
                Thread.Sleep(1000);
            }
        }

        Console.WriteLine("Дякуємо, оператор з вами звʼяжеться найближчим часом!");
    }
}
