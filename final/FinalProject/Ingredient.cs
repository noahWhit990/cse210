public abstract class Ingredient
{
    protected string _name;
    protected double _quantity;

    public Ingredient(string name, double quantity)
    {
        _name = name;
        _quantity = quantity;
    }

    public abstract void DisplayIngredient();

    public string GetName()
    {
        return _name;
    }

    public double GetQuantity()
    {
        return _quantity;
    }
}