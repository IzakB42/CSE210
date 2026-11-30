class CheckList : BaseGoal
{
    private int _timesCompleted;
    private int _timesToComplete;
    private int _bonusPoints;

    public CheckList(string name, string description, int points, bool complete, string goalType, int timesCompleted, int toComplete, int bonusPoints)
    : base (name, description, points, complete, goalType)
    {
        _timesCompleted = timesCompleted;
        _timesToComplete = toComplete;
        _bonusPoints = bonusPoints;
    }
    public CheckList() : base("CheckList")
    {
        _timesCompleted = 0;
        SetTimesToComplete();
        SetBonusPoints();
    }

    private void SetTimesToComplete()
    {
        Console.Write("How many times does this goal need to be accomplished for a bonus? - ");
        _timesToComplete = int.Parse(Console.ReadLine());
    }
    private void SetBonusPoints()
    {
        Console.Write("How many bonus points are received for accomplishing it that many times? - ");
        _bonusPoints = int.Parse(Console.ReadLine());
    }

    public override string GetConsoleString()
    {
        string completeString = " ";

        if (_completed)
            completeString = "X";

        return $"[{completeString}] {_name} ({_description}) {_points} points -- Currently completed: {_timesCompleted}/{_timesToComplete}";
    }
    public override int RecordEvent()
    {
        throw new NotImplementedException();
    }
}