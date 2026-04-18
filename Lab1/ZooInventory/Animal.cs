public class Animal
{
    public string Name { get; set; }
    public string Species { get; set; }
    public int Age { get; set; }

    public Animal(string name, string species, int age)
    {
        Name = name;
        Species = species;
        Age = age;
    }

    public override string ToString()
    {
        return $"{Species} — {Name}, {Age} рокiв";
    }
}
