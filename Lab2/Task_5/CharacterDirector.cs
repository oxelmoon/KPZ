public class CharacterDirector
{
    public Character CreateHero(ICharacterBuilder builder)
    {
        return builder
            .SetName("Aurora")
            .SetHeight(1.75)
            .SetBodyType("Athletic")
            .SetHairColor("Blonde")
            .SetEyeColor("Green")
            .SetOutfit("Silver Armor")
            .AddItem("Magic Sword")
            .AddItem("Healing Potion")
            .AddDeed("Saved the village")
            .AddDeed("Defeated the dragon")
            .Build();
    }

    public Character CreateEnemy(ICharacterBuilder builder)
    {
        return builder
            .SetName("Darklord Nox")
            .SetHeight(2.1)
            .SetBodyType("Muscular")
            .SetHairColor("Black")
            .SetEyeColor("Red")
            .SetOutfit("Dark Cloak")
            .AddItem("Poison Dagger")
            .AddItem("Dark Crystal")
            .AddDeed("Burned the forest")
            .AddDeed("Cursed the kingdom")
            .Build();
    }
}
