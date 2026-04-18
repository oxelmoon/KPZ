public class MobileApp : SubscriptionCreator
{
    public override ISubscription CreateSubscription()
    {
        Console.WriteLine("Створення через MobileApp...");
        return new EducationalSubscription();
    }
}
