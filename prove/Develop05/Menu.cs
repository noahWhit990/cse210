public class Menu
{
    private List<Goal> _goals = new List<Goal>();
    private int _totalPoints;
    private int _level;

    public void AddGoal(Goal goal)
    {
        _goals.Add(goal);
    }

    public void DisplayPoints()
    {
        Console.WriteLine($"You have {_totalPoints} points.");
    }

    public void ListGoals()
    {
        Console.WriteLine("The goals are:");
        foreach(Goal goal in _goals)
        {
            goal.Display();
            Console.WriteLine();
        }
    }

    public void SaveGoals()
    {
        Console.Write("What is the filename? ");
        string filename = Console.ReadLine();

        using (StreamWriter outputFile = new StreamWriter(filename))
        {
            outputFile.WriteLine(_totalPoints);
            foreach (Goal goal in _goals)
            {
                outputFile.WriteLine(goal.GetSaveString());
            }
        }
    }

    public void LoadGoals()
    {
        Console.Write("What is the filename? ");
        string filename = Console.ReadLine();
        string[] lines = System.IO.File.ReadAllLines(filename);

        _goals = [];

        foreach (string line in lines)
        {
            string[] parts = line.Split(",");
            if (parts.Length == 1)
            {
                _totalPoints = int.Parse(parts[0]);
            }
            else if (parts[0] == "EternalGoal")
            {
                EternalGoal eternal = new EternalGoal(parts[1], parts[2], int.Parse(parts[3]));
                AddGoal(eternal);
            }
            else if (parts[0] == "SimpleGoal")
            {
                SimpleGoal simple = new SimpleGoal(parts[1], parts[2], int.Parse(parts[3]), bool.Parse(parts[4]));
                AddGoal(simple);
            }
            else if (parts[0] == "ChecklistGoal")
            {
                ChecklistGoal checklist = new ChecklistGoal(parts[1], parts[2], int.Parse(parts[3]), int.Parse(parts[4]), int.Parse(parts[5]), int.Parse(parts[6]));
                
                if(checklist.EvalTimesCompleted())
                {
                    checklist.SetCompleted();
                }

                AddGoal(checklist);
            }
        }
    }

    public void RecordActivity()
    {
        Console.WriteLine("Your goals:");

        int i = 1;
        foreach(Goal goal in _goals)
        {
            Console.WriteLine($"{i}. {goal.GetTitle()}");
            i++;
        }
        Console.Write("What goal did you accomplish? ");
        int input = int.Parse(Console.ReadLine());
        Goal completedGoal = _goals[input - 1];
        if (!completedGoal.GetCompleted())
        {
            if (completedGoal.GetGoalType() == "SimpleGoal")
            {
                _totalPoints += completedGoal.GetPoints();
                completedGoal.SetCompleted();
                Console.WriteLine($"Congratulations! You have earned {completedGoal.GetPoints()} points!");
            }
            else if (completedGoal.GetGoalType() == "EternalGoal")
            {
                _totalPoints += completedGoal.GetPoints();
                Console.WriteLine($"Congratulations! You have earned {completedGoal.GetPoints()} points!");
            }
            else if (completedGoal.GetGoalType() == "ChecklistGoal")
            {
                ChecklistGoal checklistGoal = (ChecklistGoal)completedGoal;

                checklistGoal.IncreaseCompleted();

                if(checklistGoal.EvalTimesCompleted())
                {
                    _totalPoints += checklistGoal.GetPoints() + checklistGoal.GetBonus();
                    Console.WriteLine($"Congratulations! You have earned {checklistGoal.GetPoints() + checklistGoal.GetBonus()} points!");
                }
                else if(!checklistGoal.EvalTimesCompleted())
                {
                    _totalPoints += checklistGoal.GetPoints();
                    Console.WriteLine($"Congratulations! You have earned {checklistGoal.GetPoints()} points!");
                }
            }
        }
        else
        {
            Console.WriteLine("You have already completed this goal!");
        }
    }

    public void DisplayLevel()
    {
        _level = _totalPoints / 500 + 1;
        Console.WriteLine($"You are level {_level}. Good job!");
    }
}