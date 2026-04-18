public class Warrior : IHero
{
    public string GetDescription() => "Warrior";
    public int GetPower() => 50;
}

public class Mage : IHero
{
    public string GetDescription() => "Mage";
    public int GetPower() => 40;
}

public class Palladin : IHero
{
    public string GetDescription() => "Palladin";
    public int GetPower() => 45;
}
