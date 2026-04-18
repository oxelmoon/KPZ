public class EducationalSubscription : ISubscription
{
    public decimal MonthlyFee => 70;
    public int MinPeriodMonths => 1;
    public List<string> Channels => new() { "Наука", "Документальнi", "Освiта" };

    public void ShowDetails()
    {
        Console.WriteLine("Educational Subscription:");
        Console.WriteLine($"  Fee: {MonthlyFee} грн/мiс");
        Console.WriteLine($"  Min Period: {MinPeriodMonths} мiс");
        Console.WriteLine($"  Channels: {string.Join(", ", Channels)}");
    }
}
