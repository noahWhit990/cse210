public class CountedIngredient : Ingredient
{
    public CountedIngredient(string name, double quantity) : base(name, quantity)
    {

    }

    public override void DisplayIngredient()
    {
        Console.WriteLine($"{_quantity} {_name}");
    }
}