using System.Drawing;

public class ChecklistGoal : Goal
{
    private int? _timesRequired;
    private int? _bonusPoints;
    private int? _timesCompleted;
    

    //Is it okay to make the Register function virtual in the base class, even though some classes don't use all the parameters they receive? 
     public override void Register(string completed, string name, string description, int? points, int? timescompleted, int? timesRequired, int? bonusPoints)
    {
        _name = name;
        _description = description;
        _points = points;
        _timesCompleted = timescompleted;
        _timesRequired = timesRequired;
        _bonusPoints = bonusPoints;
        _completed = completed == "True"; //I Restore state when loading.
    }
   
   
    public override void RecordEvent(){
        
        if(_completed)
        {
            Console.WriteLine("Este objetivo ya estaba completado.");
            return;
        }

        _timesCompleted += 1;
        AddPoints(_points);
        Console.WriteLine($"Felicidades! Ganaste {_points} puntos.");

        if(_timesCompleted >= _timesRequired)
        {
            _completed = true;
            AddPoints(_bonusPoints);
            Console.WriteLine($"Felicidades has completado este Objetivo! Bonus: {_bonusPoints} puntos.");
        }
    }

    
   public override void ExtraMenu(int goalType)
    {
        Console.Write("What is the name of your goal? ");
        string name = Console.ReadLine(); 

        Console.Write("What is a short description of it? ");
        string description = Console.ReadLine(); 
        
        Console.Write("What is the amount of points associated with his goal? ");
        string goalPoints = Console.ReadLine(); 
       
        Console.Write("How many times does this goal need to be acomplished for a bonus? ");
        string timesRequired = Console.ReadLine(); 
        
        Console.Write("What is the bonus for accomplishing it that many times? ");
        string bonusPoints = Console.ReadLine(); 
      
        _name = name;
        _description = description;  
        _points = int.Parse(goalPoints);
        _timesCompleted = 0;
        _timesRequired = int.Parse(timesRequired);
        _bonusPoints = int.Parse(bonusPoints);
    }
    

    public override string Display()
    {
        return $"ChecklistGoal | [{IsCompleted(_completed)}] - {_name} - ({_description}) - {_points} > Currently completed: - {_timesCompleted}/{_timesRequired} > Bonus: - {_bonusPoints}";
    }


    public override string Serialize()
    {
        return $"ChecklistGoal|{_completed}|{_name}|{_description}|{_points}|{_timesCompleted}|{_timesRequired}|{_bonusPoints}";
    }
}