class EternalGoal : BaseGoal
{
    public EternalGoal(string name, string description, int points, bool complete, string goalType)
    : base (name, description, points, complete, goalType)
    {
    }
    public EternalGoal() : base("EternalGoal")
    {
    }




    public override string GetConsoleString()
    {
        return base.GetConsoleString();
    }
    public override string GetFileString()
    {
        return base.GetFileString();
    }
    public override int RecordEvent()
    {
        throw new NotImplementedException();
    }
}