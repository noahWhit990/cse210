public class MealSchedule
{
    private List<ScheduledMeal> _scheduledMeals = new List<ScheduledMeal>();

    public void DisplaySchedule()
    {
        foreach (ScheduledMeal scheduledMeal in _scheduledMeals)
        {
            Console.WriteLine($"{scheduledMeal.GetDay()} for {scheduledMeal.GetMealType()}: {scheduledMeal.GetMeal().GetName()}");
        }
    }

    public void AddScheduledMeal(MealCollection mealCollection)
    {
        int i = 0;
        foreach (Meal meal in mealCollection.GetMeals())
        {
            i++;
            Console.WriteLine($"{i}) {meal.GetName()}");
        }
        Console.Write("Enter the meal you want to add to the schedule: ");
        int index = int.Parse(Console.ReadLine());
        Meal chosenMeal = mealCollection.GetMeal(index - 1);
        Console.Write("Enter the day of week you want to schedule this meal: ");
        string input = Console.ReadLine();
        DayOfWeek day = Enum.Parse<DayOfWeek>(input.Trim(), true);
        Console.Write("Enter the type of meal (breakfast, lunch, dinner): ");
        string type = Console.ReadLine();
        MealType mealType = Enum.Parse<MealType>(type.Trim(), true);

        bool add = true;
        foreach(ScheduledMeal existingMeal in _scheduledMeals)
        {
            if (existingMeal.GetDay() == day && existingMeal.GetMealType() == mealType)
            {
                Console.WriteLine("There is already a meal at this time on this day.");
                add = false;
                break;
            }
        }
        if (add)
        {
            ScheduledMeal scheduledMeal = new ScheduledMeal(chosenMeal, day, mealType);
            _scheduledMeals.Add(scheduledMeal);
        }
    }

    public void RemoveScheduledMeal()
    {
        int i = 0;
        foreach (ScheduledMeal scheduledMeal in _scheduledMeals)
        {
            i++;
            Console.WriteLine($"{i}) {scheduledMeal.GetDay()} - {scheduledMeal.GetMealType()} - {scheduledMeal.GetMeal().GetName()}");
        }
        Console.Write("Enter the meal you want to remove from the schedule: ");
        int index = int.Parse(Console.ReadLine());
        _scheduledMeals.RemoveAt(index - 1);
    }

    public void ClearSchedule()
    {
        _scheduledMeals.Clear();
    }
}