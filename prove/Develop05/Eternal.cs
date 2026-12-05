class EternalGoal : BaseGoal
{
    public EternalGoal(string name, string description, int points, bool complete, string goalType)
    : base (name, description, points, complete, goalType)
    {
        _completed = false;
    }
    public EternalGoal() : base("EternalGoal")
    {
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
        return base.GetFileString();
    }
    public override int RecordEvent()
    {
        
        return _points;
    }
}