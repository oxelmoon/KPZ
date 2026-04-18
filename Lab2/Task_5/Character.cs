public class Character
{
    public string Name { get; set; }
    public string Role { get; set; } 
    public double Height { get; set; }
    public string BodyType { get; set; }
    public string HairColor { get; set; }
    public string EyeColor { get; set; }
    public string Outfit { get; set; }
    public List<string> Inventory { get; set; } = new();
    public List<string> Deeds { get; set; } = new();

    public void Show()
    {
        Console.WriteLine($"\n=== {Role}: {Name} ===");
        Console.WriteLine($"Height: {Height} m");
        Console.WriteLine($"Body: {BodyType}");
        Console.WriteLine($"Hair: {HairColor}, Eyes: {EyeColor}");
        Console.WriteLine($"Outfit: {Outfit}");
        Console.WriteLine($"Inventory: {string.Join(", ", Inventory)}");
        Console.WriteLine($"{(Role == "Hero" ? "Good" : "Evil")} deeds:");
        foreach (var deed in Deeds)
            Console.WriteLine($" - {deed}");
    }
}
