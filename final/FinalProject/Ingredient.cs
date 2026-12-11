public class Ingredient
{
    private string _name;
    private double _quantity;
    private string _unit;

    public Ingredient(string name, double quantity, string unit)
    {
        _name = name;
        _quantity = quantity;
        _unit = unit;
    }

    public void DisplayIngredient()
    {
        Console.WriteLine($"{_quantity} {_unit}s of {_name}");
    }
}