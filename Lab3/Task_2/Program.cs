using System;

class Program
{
    static void Main(string[] args)
    {

        IHero hero1 = new Warrior();
        Console.WriteLine($"{hero1.GetDescription()} has power {hero1.GetPower()}");

        IHero hero2 = new Mage();
        hero2 = new Sword(hero2);
        hero2 = new Armor(hero2);
        Console.WriteLine($"{hero2.GetDescription()} has power {hero2.GetPower()}");

        IHero hero3 = new Palladin();
        hero3 = new Armor(hero3);
        hero3 = new Sword(hero3);
        hero3 = new MagicRing(hero3);
        Console.WriteLine($"{hero3.GetDescription()} has power {hero3.GetPower()}");

    }
}
