public class ShoppingList
{
    private List<Item> _items = new List<Item>();

    public void DisplayItems()
    {
        int i = 0;
        foreach(Item item in _items)
        {
            i++;
            Console.WriteLine($"{i}) {item.DisplayItem}");
        }
    }

    public void AddItem(Item item)
    {
        _items.Add(item);
    }

    public void RemoveItem()
    {
        int i = 0;

        foreach(Item item in _items)
        {
            i++;
            Console.WriteLine($"{i}) {item.DisplayItem}");
        }

        Console.Write("Which item would you like to remove? ");
        int input = int.Parse(Console.ReadLine());

        _items.RemoveAt(input - 1);
    }

    public double GetTotalPrice()
    {
        double totalPrice = 0;
        foreach(Item item in _items)
        {
            totalPrice += item.GetPrice();
        }
        return totalPrice;
    }

    public void CreateShoppingList()
    {
        
    }

    public void AddCustomItem()
    {
        
    }

    public void MarkAsPurchased()
    {
        
    }
}