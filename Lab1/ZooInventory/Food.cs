public class Food
{
    public string FoodType { get; set; }
    public int QuantityKg { get; set; }

    public Food(string type, int quantityKg)
    {
        FoodType = type;
        QuantityKg = quantityKg;
    }

    public override string ToString()
    {
        return $"{FoodType} — {QuantityKg} кг";
    }
}
