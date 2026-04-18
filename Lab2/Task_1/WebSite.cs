public class WebSite : SubscriptionCreator
{
    public override ISubscription CreateSubscription()
    {
        Console.WriteLine("Створення через WebSite...");
        return new DomesticSubscription();
    }
}
