public class ManagerCall : SubscriptionCreator
{
    public override ISubscription CreateSubscription()
    {
        Console.WriteLine("Створення через дзвiнок менеджера...");
        return new PremiumSubscription();
    }
}
