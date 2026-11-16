class SimpleGoal : BaseGoal
{
    private bool _completed;

    public SimpleGoal(string name, string description, int points) : base(name, description, points)
    {
        _completed = false;
    }

    public override string GetString()
    {
        if (_completed)
        return $"[X] {_name} ({_description})";

        else
        {
            return $"[ ] {_name} ({_description})";
        }
    }

    public override void RecordEvent()
    {
        _completed = true;
    }
}