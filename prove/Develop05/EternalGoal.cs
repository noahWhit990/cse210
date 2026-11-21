public class EternalGoal : Goal
{
    public EternalGoal(string title, string description, int points) : base(title, description, points)
    {
        _title = title;
        _description = description;
        _points = points;
    }

    public override void Display()
    {
        Console.WriteLine($"[ ] {_title} ({_description})");
    }

    public override string GetSaveString()
    {
        return $"EternalGoal,{_title},{_description},{_points}";
    }

    public override string GetGoalType()
    {
        return "EternalGoal";
    }
}