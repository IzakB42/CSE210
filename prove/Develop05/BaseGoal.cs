abstract class BaseGoal
{
    protected int _points;
    protected string _description;
    protected string _name;

    public BaseGoal(string name, string description, int points)
    {
        _name = name;
        _description = description;
        _points = points;
    }
    public abstract string GetString();
    
    public abstract void RecordEvent();
}