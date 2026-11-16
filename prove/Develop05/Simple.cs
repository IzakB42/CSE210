class SimpleGoal : BaseGoal
{
    private bool _completed;

    public SimpleGoal(string name, string description, int points) : base(name, description, points)
    {
        _completed = false;
    }

    public override string GetString()
    {
        return $"[{_points}] {_name} ({_description})";
    }

    public override void RecordEvent()
    {
        throw new NotImplementedException();
    }
}