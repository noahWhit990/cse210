public class MealCollection
{
    private List<Meal> _meals = new List<Meal>();

    public void AddMeal(Meal meal)
    {
        _meals.Add(meal);
    }

    public void RemoveMeal()
    {
        int i = 0;

        foreach(Meal meal in _meals)
        {
            i++;
            Console.WriteLine($"{i}) {meal.DisplayRecipe}");
        }

        Console.Write($"Which meal do you want to remove? ");
        int input = int.Parse(Console.ReadLine());
        _meals.RemoveAt(input - 1);
    }

    public void DisplayMeals()
    {
        foreach(Meal meal in _meals)
        {
            meal.DisplayRecipe();
        }
    }

    public List<Meal> GetMeals()
    {
        return _meals;
    }
}