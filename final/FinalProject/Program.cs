using System;

class Program
{
    static void Main(string[] args)
    {
        MealPlanner planner = new MealPlanner();

        Console.WriteLine("Welcome to the Meal Planner!");

        int input = 0;

        while (input != 5)
        {
            Console.WriteLine("1) Manage Recipes");
            Console.WriteLine("2) Manage Weekly Plan");
            Console.WriteLine("3) Save");
            Console.WriteLine("4) Load");
            Console.WriteLine("5) Exit");

            Console.Write("Please enter an option: ");
            input = int.Parse(Console.ReadLine());

            if (input == 1)
            {
                planner.ManageRecipes();
            }
            else if (input == 2)
            {
                planner.ManageSchedule();
            }
            else if (input == 3)
            {
                planner.Save();
            }
            else if (input == 4)
            {
                planner.Load();
            }
        }
    }
}