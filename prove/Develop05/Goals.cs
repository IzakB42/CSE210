class Goals
{
    private List<BaseGoal> _goals;
    private int _totalPoints;

    public void LoadGoals()
    {
        
    }
    public void SaveGoals()
    {
        using (StreamWriter outputFile = new StreamWriter("goals.txt"))
        {
            foreach(BaseGoal goal in _goals)
            {
                outputFile.WriteLine(goal.GetString());
            }
        }
    }
    public void DisplayGoals()
    {
        int i = 1;

        foreach(BaseGoal goal in _goals)
        {
            Console.WriteLine($"{i}. {goal.GetString()}");
            i++;
        }

        Console.WriteLine($"You have {_totalPoints} points.");
    }
    public string DisplayScore()
    {
        return $"";
    }
    public void PointTracker()
    {
        
    }
    public void AddGoal(BaseGoal goal)
    {
        _goals.Add(goal);
    }
}