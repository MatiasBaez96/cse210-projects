using System.Net;

public class BreathingActivity: Activity
{   
    private bool _isAlternate = false;
    
    public BreathingActivity()
      : base("Breathing Activity", 
        "This activity will help you relax by walking your through breathing in and out slowly. Clear your mind and focus on your breathing") 
    { 
      
    }   

    public void Run()
    {
       bool isRunning = true;
       
       while(isRunning)
       {
        DisplayStartingMessage();
        
          string response = Console.ReadLine();
          try
            {
              _duration = int.Parse(response);
              isRunning = false;
              GetReady();
              BreatheCycles();
              DisplayEndingMessage();
            }

            catch (FormatException)
            {
              Console.Clear();
              Console.WriteLine("You must insert a number");
              ShowSpinner(_spinnerDuration);
            }          
        }
       }  
  
  private void BreatheCycles()
  {
    DateTime startTime = DateTime.Now;
    DateTime endTime = startTime.AddSeconds(_duration);

    string breathingText;
    while(DateTime.Now < endTime)
    {
      _isAlternate  =! _isAlternate ;

      if(_isAlternate )
        {
          breathingText = "Breath in...";
          Console.WriteLine("");
        }
      else
        {
          breathingText = "Breath out...";           
        }
             
        Console.Write(breathingText);
        ShowCountDown(_countdown);
        Console.WriteLine("");
    }
  }
}
