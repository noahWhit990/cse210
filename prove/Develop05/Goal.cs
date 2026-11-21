public abstract class Goal
{
    protected string _title;
    protected string _description;
    protected int _points;
    protected bool _completed;

    public Goal(string title, string description, int points, bool completed)
    {
        _title = title;
        _description = description;
        _points = points;
        _completed = completed;
    }

    public Goal(string title, string description, int points)
    {
        _title = title;
        _description = description;
        _points = points;
    }

    public string GetTitle()
    {
        return _title;
    }

    public virtual void Display()
    {
        if(_completed == true)
        {
            Console.WriteLine($"[X] {_title} {_description}");
        }
        else
        {
            Console.WriteLine($"[ ] {_title} {_description}");
        }
    }

    public void SetCompleted()
    {
        _completed = true;
    }

    public abstract string GetSaveString();

    public abstract string GetGoalType();

    public int GetPoints()
    {
        return _points;
    }

    public bool GetCompleted()
    {
        return _completed;
    }
}