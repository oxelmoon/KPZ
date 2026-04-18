public class HeroBuilder : ICharacterBuilder
{
    private Character _hero = new() { Role = "Hero" };

    public ICharacterBuilder SetName(string name) { _hero.Name = name; return this; }
    public ICharacterBuilder SetHeight(double height) { _hero.Height = height; return this; }
    public ICharacterBuilder SetBodyType(string body) { _hero.BodyType = body; return this; }
    public ICharacterBuilder SetHairColor(string color) { _hero.HairColor = color; return this; }
    public ICharacterBuilder SetEyeColor(string color) { _hero.EyeColor = color; return this; }
    public ICharacterBuilder SetOutfit(string outfit) { _hero.Outfit = outfit; return this; }
    public ICharacterBuilder AddItem(string item) { _hero.Inventory.Add(item); return this; }
    public ICharacterBuilder AddDeed(string deed) { _hero.Deeds.Add(deed); return this; }

    public Character Build() => _hero;
}
