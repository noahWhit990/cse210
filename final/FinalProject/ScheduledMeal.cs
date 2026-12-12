public class ScheduledMeal
{
    private Meal _meal;
    private DayOfWeek _day;
    private MealType _mealType;

    public ScheduledMeal(Meal meal, DayOfWeek day, MealType mealType)
    {
        _meal = meal;
        _day = day;
        _mealType = mealType;
    }

    public DayOfWeek GetDay()
    {
        return _day;
    }

    public MealType GetMealType()
    {
        return _mealType;
    }

    public Meal GetMeal()
    {
        return _meal;
    }
}