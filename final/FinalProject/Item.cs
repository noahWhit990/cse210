public class Item
{
    private string _name;
    private bool _purchasedStatus;
    private double _price;
    private double _neededQuantity;

    public Item(string name, double price, double neededQuantity)
    {
        _name = name;
        _price = price;
        _neededQuantity = neededQuantity;
    }

    public void DisplayItem()
    {
        Console.WriteLine($"{_name}: {_neededQuantity} needed at {_price}.");
    }

    public double GetPrice()
    {
        return _price;
    }
}