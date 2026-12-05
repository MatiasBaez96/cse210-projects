public class ChecklistGoal : Goal
{
    /*
     3. Establece un objetivo tipo lista de verificación que deba cumplirse un número 
     determinado de veces para darse por completado. Cada vez que el usuario registra este 
     objetivo, obtiene una recompensa; al alcanzar la cantidad deseada, recibe además una 
     bonificación adicional.
     Por ejemplo, si defines el objetivo de asistir al templo 10 veces, el usuario podría 
     obtener 50 puntos por cada visita, más una bonificación de 500 puntos al completar la
     décima asistencia.

    */
    
    private int _timesRequired;
    private int _bonusPoints;
    private int _timesCompleted;

    public ChecklistGoal()
    {
        
    }

    public void Register(string name, string description, int goalId){
        _name = name;
        _description = description;
        _goaldId = goalId;
    }
    
   public override void ExtraMenu()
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
        _goalPoints = int.Parse(goalPoints);
        _timesRequired = int.Parse(timesRequired);
        _bonusPoints = int.Parse(bonusPoints);
    }
    
    public override string Display()
    {
        return $"ChecklistGoal | [{IsCompleted()}] - {_name} - ({_description}) - {_goalPoints} -- Currently completed: - {_timesCompleted}/{_timesRequired}";
    }
     public override void Load(){}
}