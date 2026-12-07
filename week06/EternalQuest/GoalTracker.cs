using System.ComponentModel.DataAnnotations;

public class GoalTracker
{
    private List<Goal> _goals = new();
     List<int> _idList = new();
    private string response;
    private int _goalId;
    private bool _isRunning = true;
    
    
    public GoalTracker()
    {
        //What benefits can I get from constructors??
    }


    public void CreateNewGoal()
    {   
        _isRunning = true;
        while(_isRunning)
        {
            Console.WriteLine("The types of Goals are:");
            Console.WriteLine("  1. Simple Goal");
            Console.WriteLine("  2. Eternal Goal");
            Console.WriteLine("  3. CheckList Goal");
            Console.WriteLine("  4. Negative Goal"); 
            Console.Write(    "Which type of goal would you like to create? ");
            
            response = Console.ReadLine();
            
            if(response == "1")
            {     
               CreateGoal(int.Parse(response), false);         
            }
            else if(response == "2")
            { 
               CreateGoal(int.Parse(response), false);        
            }
            else if(response == "3")
            {               
               CreateGoal(int.Parse(response), false);            
            }
            else if(response == "4")
            {
               CreateGoal(int.Parse(response), false);
            }
            else
            {
               Console.WriteLine("You must select one of the options"); 
            }

            _idList.Add(_goalId);
        }  
    }
    

    private void CreateGoal(int goalType, bool questionsDisabled, string completed = null, string name = null, string description= null, int? points = null, int? timescompleted = null, int? timesRequired = null, int? bonusPoints = null)
    {   
        _isRunning = false; 
        _goalId = goalType;   
        
        // .Adding an 'else' at the end with a return allowed me to avoid initializing this object.
        // .Now I can make the base class abstract.
        // .Without the 'else' block, I couldn't to initialize the Goal object
        // because the base class was abstract.
        Goal goal;

        // NOTE HOW I IMPROVED THIS SECTION:
        //  .Instead of calling '_goals.add()' in every IF statement, 
        //  I did it just once at the end.
        if(goalType == 1)
        {     
           goal = new SimpleGoal();
        }
        else if(goalType == 2)
        {
           goal = new EternalGoal();
        }
        else if(goalType == 3)
        {
           goal = new ChecklistGoal();       
        }
        else if(goalType == 4) // EXTRA
        {
           goal = new NegativeGoal();
        }
        else
        {
           return;
        }
        
        // SHOULD I MOVE THIS INTO A SEPARATE FUNCTION?
        if(!questionsDisabled)
        {
           goal.ExtraMenu(goalType);
        }
        
        if(questionsDisabled)
        {
          goal.Register(completed ,name, description, points, timescompleted, timesRequired, bonusPoints);  
        }
      
        _goals.Add(goal);
    }
    
    
    public void RecordEvent()
    {   
        if(_goals.Count == 0)
        {
            Console.WriteLine("There are no goals yet.");
            return;
        }

        Console.WriteLine("The goals are:");
        ListGoals();
        Console.Write("Which goal did you accomplish? ");

        if(int.TryParse(Console.ReadLine(), out int number) && number >= 1 && number <= _goals.Count)
        {
            _goals[number - 1].RecordEvent();
            Console.WriteLine($"You now have {Goal.GetPoints()} points.");
        }
        else
        {
            Console.WriteLine("Invalid goal number.");
        }
    }


    public void ListGoals()
    {   int count = 1;
        foreach(Goal goal in _goals)
        {   
            Console.WriteLine($"{count}. {goal.Display()}");
            count++;
        }
    }
    

    public void Save()
    {
        Console.Write("Choose a file name: ");
        string fileName = Console.ReadLine();
        
        if(fileName != "")
        {   
            using var writer = new StreamWriter(fileName);
            writer.WriteLine(Goal.GetPoints());
            foreach(Goal goal in _goals) 
            {
                writer.WriteLine(goal.Serialize());
            }
        }
    }


    public void Load()
    {   
        Console.Write("What is the file name? ");
        string fileName = Console.ReadLine();

        if(!File.Exists(fileName))
        {
            Console.WriteLine("File not found.");
            return;
        }

        _goals.Clear();
        using var reader = new StreamReader(fileName);

        Goal.SetPoints(int.Parse(reader.ReadLine()));

        string linea = "";
        
        while((linea = reader.ReadLine()) != null)
        {   
            int goalType = 0;
            bool questionsDisabled = true;
            string [] colums = linea.Split('|');

            string type = colums[0].Trim();

            // 'completed' is passed as "True"/"False", and each Register converts it
            string completed = colums[1].Trim();
            string name = colums[2].Trim();
            string description = colums[3].Trim();

            // I had to make them nullable; otherwise, I would have had to initialize
            //them outside the try block. I'm not sure if using '?' this way is correct
            int? points = null;
            int? timescompleted = null;
            int? timesRequired = null;
            int? bonusPoints = null;
            
            try
            {
               points = int.Parse(colums[4]);     
               timescompleted = int.Parse(colums[5]);
               timesRequired = int.Parse(colums[6]);
               bonusPoints = int.Parse(colums[7]);
            } 
            
            catch
               {
                  // If the line is corrupted, it's skipped , before I would still create the goal by mistake
                  Console.WriteLine("Skipping invalid line in file.");
                  continue;
                }
            
            if(type == "SimpleGoal")
            {
                goalType = 1;
            }
            if(type == "EternalGoal")
            {
                goalType = 2;
            }
            if(type == "ChecklistGoal")
            {
                goalType = 3;
            }
            if(type == "NegativeGoal")
            {
                goalType = 4;
            }

            CreateGoal(goalType, questionsDisabled, completed, name, description, points, timescompleted, timesRequired, bonusPoints);
        }
    }   
}