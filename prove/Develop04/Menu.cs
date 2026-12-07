class Menu
{
    private int _choice;

    public void RunActivities()
    {
        Console.WriteLine("Menu Options");
        Console.WriteLine(" 1. Start breathing activity");
        Console.WriteLine(" 2. Start reflecting activity");
        Console.WriteLine(" 3. Start listing activity");
        Console.WriteLine(" 4. Quit");
        Console.Write("Select a choice from the menu: ");

        _choice = int.Parse(Console.ReadLine());

        while (_choice != 4)
        {
            
            if (_choice == 1)
            {
                // Breathing
            }
            else if (_choice == 2)
            {
                // Reflecting
            }
            else if (_choice == 3)
            {
                // Listing
            }
        }
        
        Console.WriteLine("Have a good day!");
    }
}