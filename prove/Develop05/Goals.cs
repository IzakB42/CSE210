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
    public void SetFileName(string name)
    {
        _filename = name;
    }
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
                outputFile.WriteLine(goal.GetFileString());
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
    public void AddPoints(int points)
    {
        _totalPoints = _totalPoints + points;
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