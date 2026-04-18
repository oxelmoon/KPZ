public class ZooInventory
{
    public List<Animal> Animals { get; set; } = new();
    public List<Enclosure> Enclosures { get; set; } = new();
    public List<Food> Foods { get; set; } = new();
    public List<Employee> Employees { get; set; } = new();

    public void PrintInventory()
    {
        Console.WriteLine("=== Тварини ===");
        foreach (var animal in Animals)
            Console.WriteLine(animal);

        Console.WriteLine("\n=== Вольєри ===");
        foreach (var enclosure in Enclosures)
        {
            Console.WriteLine($"Тип: {enclosure.Type}, Мiсткiсть: {enclosure.Capacity}, К-сть тварин: {enclosure.Animals.Count}");
        }

        Console.WriteLine("\n=== Корм ===");
        foreach (var food in Foods)
            Console.WriteLine(food);

        Console.WriteLine("\n=== Працiвники ===");
        foreach (var emp in Employees)
            Console.WriteLine(emp);
    }
}
