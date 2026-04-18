class Program
{
    static void Main()
    {
        var runway1 = new Runway();
        var runway2 = new Runway();
        var runways = new List<Runway> { runway1, runway2 };

        var commandCentre = new CommandCentre(runways);

        var aircraft1 = new Aircraft("Boeing 737", commandCentre);
        var aircraft2 = new Aircraft("Airbus A320", commandCentre);
        var aircraft3 = new Aircraft("F-16 Falcon", commandCentre);

        aircraft1.Land();
        aircraft2.Land();
        aircraft3.Land(); 
        aircraft1.TakeOff(); 
        aircraft3.Land();    
    }
}
