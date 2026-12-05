class EternalGoal : BaseGoal
{
    private int _timesCompleted;
    public EternalGoal(string name, string description, int points, bool complete, string goalType, int timesCompleted)
    : base (name, description, points, complete, goalType)
    {
        _completed = false;
        _timesCompleted = timesCompleted;
    }
    public EternalGoal() : base("EternalGoal")
    {
        _timesCompleted = 0;
    }




    public override string GetConsoleString()
    {
        string completeString = " ";

        // if statement not necessary, just to make sure it isn't marked as completed
        if (_completed)
            completeString = "X";

        return $"[{completeString}] {_name} ({_description}) {_points} points";
    }
    public override string GetFileString()
    {
        return $"{base.GetFileString()}#{_timesCompleted}";
    }
    public override int RecordEvent()
    {
        _timesCompleted+=1;
        return _points;
    }
}