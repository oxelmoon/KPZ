class Program
{
    static void Main(string[] args)
    {
        SubscriptionCreator site = new WebSite();
        ISubscription domestic = site.CreateSubscription();
        domestic.ShowDetails();

        Console.WriteLine();

        SubscriptionCreator app = new MobileApp();
        ISubscription edu = app.CreateSubscription();
        edu.ShowDetails();

        Console.WriteLine();

        SubscriptionCreator call = new ManagerCall();
        ISubscription premium = call.CreateSubscription();
        premium.ShowDetails();
    }
}
