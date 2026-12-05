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

    public int GetTimesCompleted()
    {
        return _timesCompleted;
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
        _timesCompleted++;
        return _points;
    }
    public override int LoadPoints()
    {
        int tempPoints = 0;
        for (int i = 0; i< (_timesCompleted-1); i++)
        {
            tempPoints = tempPoints + _points;
        }
        return tempPoints;
    }
}