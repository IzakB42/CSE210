class Menu
{
    private int _choice;
    private int _goaltype;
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
                Console.WriteLine("The types of Goals are:");
                Console.WriteLine("1. Simple Goal");
                Console.WriteLine("2. Eternal Goal");
                Console.WriteLine("3. Checklist Goal");
                Console.Write("What type of goal would you like to create? ");

                string _stringGoalType = Console.ReadLine();
                // Check int again
                _goaltype = int.Parse(_stringGoalType);

                if (_goaltype == 1)
                {
                    Console.Write("What is the name of your goal? ");
                    string name = Console.ReadLine();

                    Console.Write("What is a short description of it? ");
                    string description = Console.ReadLine();

                    Console.Write("What is the amount of points associated with this goal? ");
                    string _stringPoints = Console.ReadLine();
                    int points = int.Parse(_stringPoints);

                    SimpleGoal s1 = new SimpleGoal(name, description, points);
                    _menuGoals.AddGoal(s1);
                    // Console.WriteLine(s1.GetString());
                }

                else if (_goaltype == 2)
                {
                    
                }

                else if (_goaltype == 3)
                {
                    
                }
            }

            else if (_choice == 2)
            // List Goals
            {
                _menuGoals.DisplayGoals();
            }

            else if (_choice == 3)
            // Save Goals
            {
                
            }

            else if (_choice == 4)
            // Load Goals
            {
                
            }
            else if (_choice == 5)
            // Record Event
            {
                
            }
        }
        Console.WriteLine("Have a good day!");
    }
}