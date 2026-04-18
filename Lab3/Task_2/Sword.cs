public class Sword : HeroDecorator
{
    public Sword(IHero hero) : base(hero) { }

    public override string GetDescription() => _hero.GetDescription() + " with Sword";
    public override int GetPower() => _hero.GetPower() + 15;
}

public class Armor : HeroDecorator
{
    public Armor(IHero hero) : base(hero) { }

    public override string GetDescription() => _hero.GetDescription() + " wearing Armor";
    public override int GetPower() => _hero.GetPower() + 20;
}

public class MagicRing : HeroDecorator
{
    public MagicRing(IHero hero) : base(hero) { }

    public override string GetDescription() => _hero.GetDescription() + " with Magic Ring";
    public override int GetPower() => _hero.GetPower() + 10;
}
