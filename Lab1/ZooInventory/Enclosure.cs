public class Enclosure
{
    public string Type { get; set; }
    public int Capacity { get; set; }
    public List<Animal> Animals { get; set; }

    public Enclosure(string type, int capacity)
    {
        Type = type;
        Capacity = capacity;
        Animals = new List<Animal>();
    }

    public void AddAnimal(Animal animal)
    {
        if (Animals.Count < Capacity)
            Animals.Add(animal);
        else
            Console.WriteLine("Вольєр заповнений.");
    }
}
