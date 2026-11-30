using System.Runtime.InteropServices.Marshalling;

abstract class BaseGoal
{
    protected int _points;
    protected string _description;
    protected string _name;
    protected bool _completed;
    protected string _goalType;

    public BaseGoal(string name, string description, int points, bool complete, string goalType)
    {
        _name = name;
        _description = description;
        _points = points;
        _completed = complete;
        _goalType = goalType;
    }
    public BaseGoal(string goalType)
    {
        SetName();
        SetDescription();
        SetPoints();
        _completed = false;
        _goalType = goalType;
    }
    private void SetName()
    {
        Console.Write("What is the name of your goal? - ");
        _name = Console.ReadLine();  
    }
    private void SetDescription()
    {
        Console.Write($"What is the description of {_name} goal? - ");
        _description = Console.ReadLine();
    }
    private void SetPoints()
    {
        Console.Write($"How many points do you get for {_name} goal? - ");
        _points = int.Parse(Console.ReadLine());
    }

    public string GetGoalType()
    {

        return _goalType;
    }

    public bool GetCompleted()
    {
        return _completed;
    }
    public int GetPoints()
    {
        return _points;
    }
    public virtual string GetConsoleString()
    {
        string completeString = " ";

        if (_completed)
            completeString = "X";
    
        return $"[{completeString}] {_name} ({_description}) {_points} points";

    }
    public virtual string GetFileString()
    {
        string completeString = " ";

        if (_completed)
            completeString = "X";
        // Change to include # between words/ variables
        return $"[{completeString}] {_goalType} Goal Name: {_name}, Description: {_description} points: {_points}";
    }
    public void MarkComplete()
    {
        _completed = true;
    }
    public abstract int RecordEvent();
}