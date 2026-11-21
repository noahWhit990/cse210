public class ChecklistGoal : Goal
{
    private int _goalLength;
    private int _bonusPoints;
    private int _timesCompleted;

    public ChecklistGoal(string title, string description, int points, int bonus, int length, int times) : base(title, description, points)
    {
        _title = title;
        _description = description;
        _points = points;
        _goalLength = length;
        _timesCompleted = times;
        _bonusPoints = bonus;
    }

    public ChecklistGoal(string title, string description, int points, int bonus, int length) : base(title, description, points)
    {
        _title = title;
        _description = description;
        _points = points;
        _goalLength = length;
        _bonusPoints = bonus;
    }

    public override void Display()
    {
        if(_completed)
        {
            Console.WriteLine($"[X] {_title} ({_description}) -- Currently Completed: {_timesCompleted}/{_goalLength}");
        }
        else
        {
            Console.WriteLine($"[ ] {_title} ({_description}) -- Currently Completed: {_timesCompleted}/{_goalLength}");
        }  
    }

    public override string GetSaveString()
    {
        return $"ChecklistGoal,{_title},{_description},{_points},{_bonusPoints},{_goalLength},{_timesCompleted}";
    }

    public void SetGoalLength(int goalLength)
    {
        _goalLength = goalLength;
    }

    public void SetBonusPoints(int points)
    {
        _bonusPoints = points;
    }

    public override string GetGoalType()
    {
        return "ChecklistGoal";
    }

    public void IncreaseCompleted()
    {
        _timesCompleted++;

        if (EvalTimesCompleted())
        {
            SetCompleted();
        }
    }

    public bool EvalTimesCompleted()
    {
        if (_timesCompleted >= _goalLength)
        {
            return true;
        }

        return false;
    }

    public int GetBonus()
    {
        return _bonusPoints;
    }
}