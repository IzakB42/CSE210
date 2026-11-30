class Goals
{
    private List<BaseGoal> _goals = new();
    private int _totalPoints;
    private string _filename;

    // public Goals()
    // {
    //     _goals = new List<BaseGoal>();
    //     _totalPoints = 0;
    // }

    public void LoadGoals()
    {
        string[] lines = System.IO.File.ReadAllLines(_filename);

        foreach (string line in lines)
        {
            
        }
    }
    public void SaveGoals()
    {
        using (StreamWriter outputFile = new StreamWriter(_filename))
        {
            foreach(BaseGoal goal in _goals)
            {
                outputFile.WriteLine(goal.GetConsoleString());
            }
        }
    }
    public void DisplayGoals()
    {
        int i = 1;

        foreach(BaseGoal goal in _goals)
        {
            Console.WriteLine($"{i}. {goal.GetConsoleString()}");
            i++;
        }

    }
    public void DisplayScore()
    {
        Console.WriteLine($"You have {_totalPoints} points.");
    }
    public void PointTracker()
    {
        foreach(BaseGoal goal in _goals)
        {
            if (goal.GetCompleted())
            {
                _totalPoints = _totalPoints + goal.GetPoints();
            }

            
        }
    }
    public BaseGoal GetGoal(int index)
    {
        return _goals[index];
    }
    public void AddGoal(BaseGoal goal)
    {
        _goals.Add(goal);
    }

    public void ObtainFileName(string file)
    {
        _filename = file;
    }
}