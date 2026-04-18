public class DomesticSubscription : ISubscription
{
    public decimal MonthlyFee => 100;
    public int MinPeriodMonths => 3;
    public List<string> Channels => new() { "Новини", "Фiльми", "Серiали" };

    public void ShowDetails()
    {
        Console.WriteLine("Domestic Subscription:");
        Console.WriteLine($"  Fee: {MonthlyFee} грн/мiс");
        Console.WriteLine($"  Min Period: {MinPeriodMonths} мiс");
        Console.WriteLine($"  Channels: {string.Join(", ", Channels)}");
    }
}
