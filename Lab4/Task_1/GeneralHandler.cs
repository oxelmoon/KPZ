public class GeneralHandler : SupportHandler
{
    public override bool Handle(string request)
    {
        if (request == "4")
        {
            Console.WriteLine("З'єднання з загальною підтримкою...");
            return true;
        }

        return NextHandler?.Handle(request) ?? false;
    }
}
