class Program
{
    static void Main(string[] args)
    {
        ZooInventory zoo = new();

        var tiger = new Animal("Шерхан", "Тигр", 4);
        var parrot = new Animal("Кеша", "Папуга", 2);
        zoo.Animals.Add(tiger);
        zoo.Animals.Add(parrot);

        var forestEnclosure = new Enclosure("Лiсовий", 2);
        forestEnclosure.AddAnimal(tiger);
        forestEnclosure.AddAnimal(parrot);
        zoo.Enclosures.Add(forestEnclosure);

        var meat = new Food("М'ясо", 40);
        var seeds = new Food("Насiння", 10);
        zoo.Foods.Add(meat);
        zoo.Foods.Add(seeds);

        var keeper = new Employee("Анна", "Доглядач");
        var vet = new Employee("Петро", "Ветеринар");
        zoo.Employees.Add(keeper);
        zoo.Employees.Add(vet);

        Console.WriteLine("Тест: виведення всiх даних\n");
        zoo.PrintInventory();

        Console.WriteLine("\nТест: тварини у вольєрi:");
        foreach (var animal in forestEnclosure.Animals)
        {
            Console.WriteLine($" - {animal.Name} ({animal.Species}) живе у вольєрi типу {forestEnclosure.Type}");
        }
    }

}
