public class PremiumSubscription : ISubscription
{
    public decimal MonthlyFee => 200;
    public int MinPeriodMonths => 6;
    public List<string> Channels => new() { "Усе включено", "4K контент", "Спорт", "Кiно" };

    public void ShowDetails()
    {
        Console.WriteLine("Premium Subscription:");
        Console.WriteLine($"  Fee: {MonthlyFee} грн/мiс");
        Console.WriteLine($"  Min Period: {MinPeriodMonths} мiс");
        Console.WriteLine($"  Channels: {string.Join(", ", Channels)}");
    }
}
