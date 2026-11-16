class Menu
{
    private int _choice;
    private int _goaltype;

    public void RunQuest()
    {
        while(_choice != 6)
        {
            Console.Write("Select a choice from the menu: ");
            string _stringChoice = Console.ReadLine();
            // Check if input is a valid integer
            _choice = int.Parse(_stringChoice);

            if (_choice == 1)
            {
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

                    Console.WriteLine(s1.GetString());
                }
            }
        }
    }
}