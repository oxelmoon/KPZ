public class BillingHandler : SupportHandler
{
    public override bool Handle(string request)
    {
        if (request == "1")
        {
            Console.WriteLine(" З'єднання з вiддiлом бiлiнгу...");
            return true;
        }
        return NextHandler?.Handle(request) ?? false;
    }
}
