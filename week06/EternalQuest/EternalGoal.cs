using System.Drawing;

public class EternalGoal : Goal
{
 
    //Is it okay to make the Register function virtual in the base class, even though some classes don't use all the parameters they receive? 
    public override void Register(string completed, string name, string description, int? points, int? timescompleted, int? timesRequired,int? bonusPoints)
    {
        _name = name;
        _description = description;
        _points = points;
    }

    public override void RecordEvent()
    {
        AddPoints(_points);
        Console.WriteLine($"Felicidades! Ganaste {_points} puntos.");
    }

    
    public override void ExtraMenu(int goalType)
    {
        Console.Write("What is the name of your goal? ");
        string name = Console.ReadLine(); 

        Console.Write("What is a short description of it? ");
        string description = Console.ReadLine(); 

        Console.Write("What is the amount of points associated with his goal? ");
        string goalPoints = Console.ReadLine(); 
           
        _name = name;
        _description = description;
        _points = int.Parse(goalPoints);
    }    


    public override string Display()
    {
        return $"EternalGoal | [{IsCompleted(_completed)}] - {_name} - ({_description}) - {_points}";
    }


    //Save format
    public override string Serialize()
    {
        return $"EternalGoal|{_completed}|{_name}|{_description}|{_points}|0|0|0";
    }
}