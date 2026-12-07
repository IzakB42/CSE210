using System.ComponentModel.DataAnnotations;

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
        _totalPoints = 0;
        BaseGoal tempGoal;
        string[] lines = System.IO.File.ReadAllLines(_filename);

        foreach (string line in lines)
        {
            string[] parts = line.Split('#');

            string name = parts[0];
            string description = parts[1];
            int points = int.Parse(parts[2]);
            bool complete = bool.Parse(parts[3]);
            string type = parts[4];
            
            if (type != "SimpleGoal")
            {
                int timesCompleted = int.Parse(parts[5]);
                if (type == "CheckList")
                {
                    int timesToComplete = int.Parse(parts[6]);
                    int bonusPoints = int.Parse(parts[7]);

                    tempGoal = new CheckList(name, description, points, complete, type, timesCompleted, timesToComplete, bonusPoints);
                }
                else
                {
                    tempGoal = new EternalGoal(name, description, points, complete, type, timesCompleted);
                }
            }
            else
            {
                tempGoal = new SimpleGoal(name, description, points, complete, type);
            }

            _goals.Add(tempGoal);
            
            _totalPoints=0;
            foreach (BaseGoal goal in _goals)
            {
                AddPoints(goal.LoadPoints());
            }
        }

    }

    // public void LoadPoints()
    // {
    //     _totalPoints = 0;

    //     foreach(BaseGoal goal in _goals)
    //     {
    //         if (goal.GetGoalType() == "SimpleGoal")
    //         {
    //             if (goal.GetCompleted())
    //             {
    //                 AddPoints(goal.GetPoints());
    //             }
    //         }
    //         else if (goal.GetGoalType() == "EternalGoal")
    //         {
                
    //             for (int i = 0; i<{} ; i++);
    //         }
    //     }
    // }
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

}