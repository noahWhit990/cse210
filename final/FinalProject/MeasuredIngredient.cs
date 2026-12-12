public class MeasuredIngredient : Ingredient
{
    private string _unit;

    public MeasuredIngredient(string name, double quantity, string unit) : base(name, quantity)
    {
        _unit = unit;
    }

    public override void DisplayIngredient()
    {
        Console.WriteLine($"{_quantity} {_unit} of {_name}");
    }

    public string GetUnit()
    {
        return _unit;
    }
}