class SimpleGoal : BaseGoal
{
    public SimpleGoal(string name, string description, int points, bool complete, string goalType)
    : base (name, description, points, complete, goalType)
    {
    }
    public SimpleGoal() : base("SimpleGoal")
    {
        
    }

    public override int RecordEvent()
    {
        MarkComplete();
        return _points;
        // Marks _completed as true and returns _points
    }

    public override int LoadPoints()
    {
        int tempPoints = 0;

        if (_completed)
        {
            tempPoints = _points;
        }
        else
        {
            tempPoints = 0;
        }
        return tempPoints;
    }
}