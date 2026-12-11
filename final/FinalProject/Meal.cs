public class Meal
{
    private List<Ingredient> _ingredients = new List<Ingredient>();
    private string _name;
    private string _instructions;

    public Meal(string name, List<Ingredient> ingredients, string instructions)
    {
        _ingredients = ingredients;
        _name = name;
        _instructions = instructions;
    }

    public void DisplayRecipe()
    {
        Console.WriteLine($"{_name}");
        Console.WriteLine($"Ingredients:");
        foreach(Ingredient ingredient in _ingredients)
        {
            ingredient.DisplayIngredient();
        }
        Console.WriteLine($"\nInstructions:\n{_instructions}");
    }

    public void AddIngredient(Ingredient ingredient)
    {
        _ingredients.Add(ingredient);
    }

    public void RemoveIngredient()
    {
        int i = 0;

        foreach(Ingredient ingredient in _ingredients)
        {
            i++;
            Console.Write($"{i}) {ingredient.DisplayIngredient}");
        }
        Console.Write("What ingredient would you like to remove? ");
        int input = int.Parse(Console.ReadLine());

        _ingredients.RemoveAt(input - 1);
    }
}