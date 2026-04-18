public interface ICharacterBuilder
{
    ICharacterBuilder SetName(string name);
    ICharacterBuilder SetHeight(double height);
    ICharacterBuilder SetBodyType(string body);
    ICharacterBuilder SetHairColor(string color);
    ICharacterBuilder SetEyeColor(string color);
    ICharacterBuilder SetOutfit(string outfit);
    ICharacterBuilder AddItem(string item);
    ICharacterBuilder AddDeed(string deed);
    Character Build();
}
