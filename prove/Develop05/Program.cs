using System;

class Program
{
    static void Main(string[] args)
    {
        Menu menu = new Menu();

        int choice = 0;
        while(choice != 7)
        {
            Console.WriteLine();
            menu.DisplayPoints();
            Console.WriteLine();

            Console.Write("""
            Menu Options:
                1. Create New Goal
                2. List Goals
                3. Save Goals
                4. Load Goals
                5. Record Event
                6. Show Level
                7. Quit
            Select a choice from the menu: 
            """);
            choice = int.Parse(Console.ReadLine());
            if(choice == 1)
            {
                Console.Write("""
                These are the types of goals:
                    1. Simple Goal
                    2. Eternal Goal
                    3. Checklist Goal
                What type of goal would you like to create? 
                """);
                int goalType = int.Parse(Console.ReadLine());
                Console.Write("What is the title of your goal? ");
                string title = Console.ReadLine();
                Console.Write("Write a short description: ");
                string desc = Console.ReadLine();
                Console.Write("What is the amount of points associated with this goal? ");
                int points = int.Parse(Console.ReadLine());
                
                if(goalType == 1)
                {
                    Goal simple = new SimpleGoal(title, desc, points);
                    
                    menu.AddGoal(simple);
                }
                else if (goalType == 2)
                {
                    Goal eternal = new EternalGoal(title, desc, points);
                    
                    menu.AddGoal(eternal);
                }
                else if (goalType == 3)
                {
                    Console.Write("How many times does this goal need to be completed for a bonus? ");
                    int length = int.Parse(Console.ReadLine());
                    Console.Write("What is the bonus for accomplishing it that many times? ");
                    int bonus = int.Parse(Console.ReadLine());
                    Goal checklist = new ChecklistGoal(title, desc, points, bonus, length);
                    
                    menu.AddGoal(checklist);
                }
            }
            else if (choice == 2)
            {
                menu.ListGoals();
            }
            else if (choice == 3)
            {
                menu.SaveGoals();
            }
            else if (choice == 4)
            {
                menu.LoadGoals();
            }
            else if (choice == 5)
            {
                menu.RecordActivity();
            }
            else if (choice == 6)
            {
                menu.DisplayLevel();
            }
        }
    }
}