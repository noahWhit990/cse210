public class Meal
{
    private List<Ingredient> _ingredients = new List<Ingredient>();
    private string _name;
    private string _instructions;

    public Meal(string name)
    {
        _name = name;
    }

    public Meal(string name, List<Ingredient> ingredients, string instructions)
    {
        _name = name;
        _ingredients = ingredients;
        _instructions = instructions;
    }

    public void DisplayRecipe()
    {
        Console.WriteLine($"{_name}\n");
        Console.WriteLine($"Ingredients:");
        foreach(Ingredient ingredient in _ingredients)
        {
            ingredient.DisplayIngredient();
        }
        Console.WriteLine($"\nInstructions:\n{_instructions}");
    }

    public void AddIngredient()
    {
        Console.Write("Ingredient Name: ");
        string name = Console.ReadLine();
        Console.Write("Quantity (decimals only): ");
        double quantity = double.Parse(Console.ReadLine());
        Console.Write("Measuring Unit ('count' if not measured): ");
        string unit = Console.ReadLine();

        if(unit.ToLower() == "count")
        {
            _ingredients.Add(new CountedIngredient(name, quantity));
        }
        else
        {
            _ingredients.Add(new MeasuredIngredient(name, quantity, unit));
        }
    }

    public void RemoveIngredient()
    {
        int i = 0;

        foreach(Ingredient ingredient in _ingredients)
        {
            i++;
            Console.Write($"\n{i}) ");
            ingredient.DisplayIngredient();
        }
        Console.Write("What ingredient would you like to remove? ");
        int input = int.Parse(Console.ReadLine());

        _ingredients.RemoveAt(input - 1);
    }

    public void SetInstructions(string instructions)
    {
        _instructions = instructions;
    }

    public void SetName(string name)
    {
        _name = name;
    }

    public string GetName()
    {
        return _name;
    }

    public List<Ingredient> GetIngredients()
    {
        return _ingredients;
    }

    public string GetInstructions()
    {
        return _instructions;
    }

    public string GetIngredientsText()
    {
        string ingredientsText = "";

        foreach (Ingredient ingredient in _ingredients)
        {
            if(ingredient is CountedIngredient)
            {
                ingredientsText += $"C,{ingredient.GetName()},{ingredient.GetQuantity()};";
            }
            else if(ingredient is MeasuredIngredient measuredIngredient)
            {
                ingredientsText += $"M,{ingredient.GetName()},{ingredient.GetQuantity()},{measuredIngredient.GetUnit()}";
            }
        }

        return ingredientsText;
    }
}
