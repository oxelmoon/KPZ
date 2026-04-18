public class TechnicalHandler : SupportHandler
{
    public override bool Handle(string request)
    {
        if (request == "2")
        {
            Console.WriteLine("З'єднання з технiчною пiдтримкою...");
            return true;
        }
        return NextHandler?.Handle(request) ?? false;
    }
}
