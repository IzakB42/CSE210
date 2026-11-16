class EternalGoal : BaseGoal
{
    public EternalGoal(string name, string description, int points) : base(name, description, points)
    {}
    public override string GetString()
    {
        throw new NotImplementedException();
    }
    public override void RecordEvent()
    {
        throw new NotImplementedException();
    }
}