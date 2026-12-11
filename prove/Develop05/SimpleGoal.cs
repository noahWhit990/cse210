public class SimpleGoal : Goal
{
    public SimpleGoal(string title, string description, int points, bool completed) : base(title, description, points, completed)
    {
        _title = title;
        _description = description;
        _points = points;
        _completed = completed;
    }

    public SimpleGoal(string title, string description, int points) : base(title, description, points)
    {
        _title = title;
        _description = description;
        _points = points;
    }

    public override string GetSaveString()
    {
        return $"SimpleGoal,{_title},{_description},{_points},{_completed}";
    }

    public override string GetGoalType()
    {
        return "SimpleGoal";
    }
}