class Menu
{
    private int _choice;
    private int _goal;
    private Goals _menuGoals;

    public void RunQuest()
    {
        _menuGoals = new Goals();
        while(_choice != 6)
        {
            Console.WriteLine("Menu Options:");
            Console.WriteLine(" 1. Create New Goal");
            Console.WriteLine(" 2. List Goals");
            Console.WriteLine(" 3. Save Goals");
            Console.WriteLine(" 4. Load Goals");
            Console.WriteLine(" 5. Record Event");
            Console.WriteLine(" 6. Quit");

            Console.Write("Select a choice from the menu: ");
            string _stringChoice = Console.ReadLine();
            // Check if input is a valid integer
            _choice = int.Parse(_stringChoice);

            if (_choice == 1)
            // Create Goal
            {
                Console.WriteLine();
                Console.WriteLine("The types of Goals are:");
                Console.WriteLine("1. Simple Goal");
                Console.WriteLine("2. Eternal Goal");
                Console.WriteLine("3. Checklist Goal");
                Console.Write("What type of goal would you like to create? ");

                string _stringGoalType = Console.ReadLine();
                // Check int again
                _goal = int.Parse(_stringGoalType);

                if (_goal == 1)
                {
                    SimpleGoal s1 = new SimpleGoal();
                    _menuGoals.AddGoal(s1);
                }

                else if (_goal == 2)
                {
                    EternalGoal e1 = new EternalGoal();
                    _menuGoals.AddGoal(e1);
                }

                else if (_goal == 3)
                {
                    CheckList c1 = new CheckList();
                    _menuGoals.AddGoal(c1);
                }
            }

            else if (_choice == 2)
            // List Goals
            {
                Console.WriteLine();
                _menuGoals.DisplayGoals();
                Console.WriteLine();
                _menuGoals.DisplayScore();
                Console.WriteLine();
            }

            else if (_choice == 3)
            // Save Goals
            {
                Console.WriteLine("Where would you like to save your goals? (type the filename, end with .txt):");
                _menuGoals.SetFileName(Console.ReadLine());

                _menuGoals.SaveGoals();
            }

            else if (_choice == 4)
            // Load Goals
            {
                Console.WriteLine("What file would you like to load goals from? (type the filename, end with .txt):");
                _menuGoals.SetFileName(Console.ReadLine());

                _menuGoals.LoadGoals();


            }
            else if (_choice == 5)
            // Record Event
            {
                // List the goals, then for the goal corresponding to the int record event

                _menuGoals.DisplayGoals();
                Console.WriteLine();
                _menuGoals.DisplayScore();
                Console.WriteLine();

                Console.Write("Which goal did you complete? Enter the number: ");
                string _goalNumber = Console.ReadLine();
                // Check int again

                int _goalIndex = int.Parse(_goalNumber)-1;

                BaseGoal tempGoal = _menuGoals.GetGoal(_goalIndex);

                if (tempGoal.GetCompleted()==false)
                {
                    _menuGoals.AddPoints(tempGoal.RecordEvent());
                    Console.WriteLine("Goal recorded");
                }
                else
                {
                    Console.WriteLine("You already completed this goal!");
                }
                Console.WriteLine();
            }

        }
        Console.WriteLine("Have a good day!");
    }
}