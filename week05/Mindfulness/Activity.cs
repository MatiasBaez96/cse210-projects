using System.Net.NetworkInformation;

public class Activity
{  
    private string _name;
    private string _description;
    private List<string> _animationStrings = new()
    {  "|",
        "/",
        "-",
        "\\",
    };

    protected int _duration; 
    protected int _countdown = 4; 
    protected int _spinnerDuration = 10;

    private static int _totalSessions = 0;
    private static int _totalSeconds = 0;
    
    protected Activity(string name, string description)
    {
       _name = name; 
       _description = description;  
    }
    protected void DisplayStartingMessage()
    {
        Console.Clear();
        Console.WriteLine($"Welcome to the {_name}");
        Console.WriteLine("");
        Console.WriteLine($"{_description}");
        Console.WriteLine("");
        Console.Write("How long, in seconds, would you like for you session? ");  
    }

    private void RegisterSession()
    {
        _totalSessions++;
        _totalSeconds += _duration;
    }

    public static void ShowStats()
    {
        Console.WriteLine($"Sessions completed: {_totalSessions} | Total time: {_totalSeconds} seconds");
        Console.WriteLine("");
    }

    protected void DisplayEndingMessage()
    {   
        RegisterSession();
        Console.WriteLine("");
        Console.WriteLine("Well done!!");
        ShowSpinner(_spinnerDuration);
        Console.WriteLine("");
        Console.WriteLine($"You have completed another {_duration} seconds of the {_name}");
        ShowSpinner(_spinnerDuration);
        Console.Clear();
    }
    protected void ShowSpinner(int seconds)
    {   
        DateTime startTime = DateTime.Now;
        DateTime endTime = startTime.AddSeconds(seconds);
            
            int i = 0;
            while(DateTime.Now < endTime)
            {   
                if(DateTime.Now >= endTime) break;
                Console.Write($"{_animationStrings[i]}");
                Thread.Sleep(1000);
                Console.Write("\b \b");     
                i = (i + 1) % _animationStrings.Count;
            }     
    }

     protected void ShowCountDown(int seconds)
    {    
       for(int i = seconds; i > 0; i--)
       {
         Console.Write(i);
         Thread.Sleep(1000);//va despues de qe se imprima caracter
         Console.Write("\b \b");
        }                      
    }

    protected void GetReady()
    {
        Console.Clear();
        Console.WriteLine("Get Ready...");
        ShowSpinner(_spinnerDuration);
    }
}