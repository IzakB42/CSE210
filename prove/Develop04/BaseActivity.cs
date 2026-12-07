using System.Buffers.Text;

class BaseActivity
{
    private int _duration;
    private DateTime _endTime;

    public BaseActivity()
    {
        ObtainDuration();
    }

    public void StartTimer()
    {
        _endTime = DateTime.Now.AddSeconds(_duration);
    }
    public bool HasTimerExpired()
    {
        return DateTime.Now > _endTime;
    }
    public void RunCountDownMessage(string message, int seconds)
    {
        Console.CursorVisible= false;
        for(int i=seconds; i>0; i--)
        {
            Console.Clear();
            Console.WriteLine($"{message} : {i}");
            Thread.Sleep(1000);
            // Tells program to sleep for 1000 milliseconds, ie 1 second.
        }
        Console.CursorVisible= true;
    }
    // public void DisplayGreeting()
    // {
        
    // }
    // public void DisplayDescription()
    // {
        
    // }
    public void DisplayEnding()
    {
        
    }
    public void DisplaySpinner(string Message, int seconds)
    {
        
    }
    public void ObtainDuration()
    {
        Console.WriteLine("How long should the duration be?");
        _duration = int.Parse(Console.ReadLine());
    }
    
    public void RunSpinnerMessage(string message, int seconds)
    {
        Console.CursorVisible=false;
        Console.Clear();
        Console.Write($"{message} ");
        DateTime endTime = DateTime.Now.AddSeconds(seconds);

        // for(int i=0; i < seconds; i++)
        while(DateTime.Now < endTime)
        {
            Console.Write("+");
            Thread.Sleep(200);
            Console.Write("\b");
            Console.Write("-");
            Thread.Sleep(200);
            Console.Write("\b");
            Console.Write("*");
            Thread.Sleep(200);
            Console.Write("\b");
            
            // \b moves the cursor back one space, overwrites the last character.
        }
        Console.CursorVisible=true;
    }

    public string GetPromptString(List<FlaggedString> prompts)
    {
        // Get random prompt and return it?
         
        foreach(FlaggedString prompt in prompts)
        {
            
        }
        return "";
    }
}