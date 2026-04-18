class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Builder Pattern Demonstration ===");

        CharacterDirector director = new();
        var hero = director.CreateHero(new HeroBuilder());
        var enemy = director.CreateEnemy(new EnemyBuilder());

        hero.Show();
        enemy.Show();

        Console.WriteLine("\n=== End of Demonstration ===");
    }
}
