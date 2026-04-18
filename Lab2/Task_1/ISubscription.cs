public interface ISubscription
{
    decimal MonthlyFee { get; }
    int MinPeriodMonths { get; }
    List<string> Channels { get; }
    void ShowDetails();
}
