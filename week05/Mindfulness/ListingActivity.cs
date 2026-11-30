
public class ListingActivity: Activity
{
    private List<string> _prompts = new()
    {
        "Think of a time when you stood up for someone else.",
        "Think of a time when you did something really difficult.",
        "Think of a time when you helped someone in need.",
        "Think of a time when you did something truly selfless."  
    };

    private int _count;
    private List<string> _responses = new();

    public ListingActivity()
        : base("Listing Activity",
        "This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area.")
    {
        
    }
     
    public void Run()
    {   
        bool isRunning = true;
        
        while (isRunning)
        {
            DisplayStartingMessage();
            string response = Console.ReadLine();
            try
            {
                _duration = int.Parse(response);
                isRunning = false;
                GetReady();       
                CollectUserResponses();
                DisplayEndingMessage();          
            }
            catch(FormatException)
            {
              Console.Clear();
              Console.WriteLine("You must insert a number");
              ShowSpinner(_spinnerDuration); 
            }                                                                      
        }    
    }
    
    private void CollectUserResponses()
    {
        DateTime startTime = DateTime.Now;
        DateTime endTime = startTime.AddSeconds(_duration);
        Console.WriteLine("List as many responses you can to the fallowing prompt:");
        Console.WriteLine($"--- {GetRandomPrompt()} ---");
        Console.Write("You may begin in: ");
        ShowCountDown(_countdown);
        Console.WriteLine("");

        while(DateTime.Now < endTime)
        {
            Console.Write("> ");
            string response = Console.ReadLine();
            _responses.Add(response);
            _count ++;
        }
        Console.WriteLine($"You listed {_count} items!");
    }

    private string GetRandomPrompt()
    {   
        Random random = new Random();
        string prompt =_prompts[random.Next(0, _prompts.Count)];
        return  prompt;
    }
    private List<string> GetListFromUser()
    {   
        return _responses;
    }
}