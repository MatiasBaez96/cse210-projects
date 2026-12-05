using System.Drawing;

public class EternalGoal : Goal
{
    /*
     2. Establece metas eternas que nunca se dan por terminadas, pero que, cada vez que el usuario las registra, le aportan cierto valor.
     Por ejemplo, cada vez que lees las Escrituras, obtienes 100 puntos.
    */
   
    
    private int _timesRequired;
    private int _bonusPoints;
    private int _timesCompleted;

    public EternalGoal()
    {
        
    }

    //BUSCAR MEJOR NOMBRE 'ExtraMenu
    public override void ExtraMenu()
    {
        Console.Write("What is the name of your goal? ");
        string name = Console.ReadLine(); 

        Console.Write("What is a short description of it? ");
        string description = Console.ReadLine(); 

        Console.Write("What is the amount of points associated with his goal? ");
        string goalPoints = Console.ReadLine(); 
        
        
        //HACER LO MISMO CON LAS DEMAS CLASES!
        _name = name;
        _description = description;
        _goalPoints = int.Parse(goalPoints);
    }    
    public override string Display()
    {
        return $"EternalGoal | [{IsCompleted()}] - {_name} - ({_description}) - {_goalPoints}";
    }
    public override void Load(){}
}