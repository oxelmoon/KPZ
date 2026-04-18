public class AccountHandler : SupportHandler
{
    public override bool Handle(string request)
    {
        if (request == "3")
        {
            Console.WriteLine("З'єднання з пiдтримкою облiкового запису...");
            return true;
        }
        return NextHandler?.Handle(request) ?? false;
    }
}
