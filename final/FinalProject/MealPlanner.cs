public class MealPlanner
{
    MealCollection _mealCollection = new MealCollection();
    MealSchedule _schedule = new MealSchedule();
    public void ManageRecipes()
    {
        Console.WriteLine("Recipe Management");

        Console.WriteLine("\n1) Create New Meal");
        Console.WriteLine("2) View Saved Meals");
        Console.WriteLine("3) Edit Existing Meals");
        Console.WriteLine("4) Remove Meal");
        Console.WriteLine("5) Return");

        Console.Write("Please enter an option: ");
        int menuChoice = int.Parse(Console.ReadLine());

        if (menuChoice == 1)
        {
            Console.Write("Please give the Meal a name: ");
            string name = Console.ReadLine();

            Meal meal = new Meal(name);

            Console.WriteLine("Now enter the ingredients: ");
            string addAnother = "Y";
            do
            {
                meal.AddIngredient();
                Console.Write("Add another ingredient (Y/N?)? ");
                addAnother = Console.ReadLine();
            } while(addAnother.ToUpper() == "Y");

            Console.Write("Now enter the instructions: ");
            string instructions = Console.ReadLine();

            meal.SetInstructions(instructions);
            Console.WriteLine("Meal successfully created:");
            meal.DisplayRecipe();

            _mealCollection.AddMeal(meal);
        }
        else if (menuChoice == 2)
        {
            _mealCollection.DisplayMeals();
        }
        else if (menuChoice == 3)
        {
            _mealCollection.DisplayMeals();
            int editMeal = -1;
            do
            {
                Console.Write("Which meal do you want to edit (0 to quit)? ");
                int mealChoice = int.Parse(Console.ReadLine());
                if (mealChoice == 0)
                {
                    return;
                }
                Meal meal = _mealCollection.GetMeal(mealChoice - 1);
                Console.WriteLine("\n1) Add Ingredient");
                Console.WriteLine("2) Remove Ingredient");
                Console.WriteLine("3) Change Name");
                Console.WriteLine("4) Change Instructions");
                Console.Write("Please enter your response: ");
                editMeal = int.Parse(Console.ReadLine());
                
                if (editMeal == 1)
                {
                    meal.AddIngredient();
                }
                else if (editMeal == 2)
                {
                    meal.RemoveIngredient();
                }
                else if (editMeal == 3)
                {
                    Console.Write("What is the new name? ");
                    string name = Console.ReadLine();

                    meal.SetName(name);
                }
                else if (editMeal == 4)
                {
                    Console.Write("Enter new instructions: ");
                    string instructions = Console.ReadLine();

                    meal.SetInstructions(instructions);
                }
            } while(editMeal != 0);
        }
        else if (menuChoice == 4)
        {
            _mealCollection.RemoveMeal();
        }
    }

    public void ManageSchedule()
    {
        Console.WriteLine("Schedule Manager\n");
        Console.WriteLine("1) View Weekly Schedule");
        Console.WriteLine("2) Add Meal to Schedule");
        Console.WriteLine("3) Remove Meal from Schedule");
        Console.WriteLine("4) Clear Schedule");
        Console.WriteLine("5) Return to Menu");
        Console.Write("Please enter your choice: ");
        int menuChoice = int.Parse(Console.ReadLine());

        if (menuChoice == 1)
        {
            _schedule.DisplaySchedule();
        }
        else if (menuChoice == 2)
        {
            _schedule.AddScheduledMeal(_mealCollection);
        }
        else if (menuChoice == 3)
        {
            _schedule.RemoveScheduledMeal();
        }
        else if (menuChoice == 4)
        {
            _schedule.ClearSchedule();
        }
    }

    public void Save()
    {
        Console.WriteLine("What is the filename?");
        string filename = Console.ReadLine();

        using (StreamWriter outputFile = new StreamWriter(filename))
        {
            foreach (Meal meal in _mealCollection.GetMeals())
            {
                outputFile.WriteLine($"{meal.GetName()}|{meal.GetIngredientsText()}|{meal.GetInstructions()}");
            }
        }
    }

    public void Load()
    {
        Console.WriteLine("What is the filename?");
        string filename = Console.ReadLine();
        string[] lines = System.IO.File.ReadAllLines(filename);

        foreach (string line in lines)
        {
            string[] parts = line.Split("|");
            string[] ingredientParts = parts[1].Split(";");
            List<Ingredient> ingredients = new List<Ingredient>();

            foreach (string part in ingredientParts)
            {
                string[] ingredientValues = part.Split(",");

                if(ingredientValues[0] == "C")
                {
                    Ingredient ingredient = new CountedIngredient(ingredientValues[1], double.Parse(ingredientValues[2]));
                    ingredients.Add(ingredient);
                }
                else if (ingredientValues[0] == "M")
                {
                    Ingredient ingredient = new MeasuredIngredient(ingredientValues[1], double.Parse(ingredientValues[2]), ingredientValues[3]);
                    ingredients.Add(ingredient);
                }
            }
            Meal meal = new Meal(parts[0], ingredients, parts[2]);
            _mealCollection.AddMeal(meal);
        }
    }
}