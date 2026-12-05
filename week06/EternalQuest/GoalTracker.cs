using System.ComponentModel.DataAnnotations;

public class GoalTracker
{
    
    //1. aca puedo tener funciones
    //2. Listas de diferentes objetos
    //3. Metodos que realizazn actividades mas generales como:
    //      1-guardado
    //      2-cargar archnivos
    //      3-hacer un Display qe se adapte al display de cada clase
    //      4-desde el Programa o main interactuo solo con esta clase 'GoalTracker' 
     
    private List<Goal> _goals = new();
     List<int> _idList = new();
    private string response;
    private int _goalId;
    private bool _isRunning = true;
    
    public GoalTracker()
    {
        //Que ventaja puedo sacar de los constructores?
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
            Console.WriteLine("  The types of Goals are:");
            Console.Write(    "Which type of goal would you like to create? ");
            
            response = Console.ReadLine();
            
            Goal goal = new();
            
            if(response == "1")
            {     
               CreateGoal(int.Parse(response), goal);         
            }
            else if(response == "2")
            { 
               CreateGoal(int.Parse(response), goal);        
            }
            else if(response == "3")
            {               
               CreateGoal(int.Parse(response), goal);            
            }
            else
            {
               Console.WriteLine("You must select one of the options"); 
            }

            _idList.Add(_goalId);
        }  
    }

    private void CreateGoal(int goalType, Goal goal)
    {   
        _isRunning = false;    //Esta bien isRunning aca?
        _goalId = goalType;   

        if(goalType == 1)
        {     
           goal = new SimpleGoal();
           goal.ExtraMenu();
          _goals.Add(goal);
        }
        if(goalType == 2)
        {
            goal = new EternalGoal();
            goal.ExtraMenu();
           _goals.Add(goal);
        }
        if(goalType == 3)
        {
           goal = new ChecklistGoal();
           goal.ExtraMenu();
          _goals.Add(goal); 
        }     
    }
    
    
    public void RecordEvent()
    {
        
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
        
            foreach(Goal goal in _goals) 
            {
                writer.WriteLine(goal.Display());
            }
        }
    }

    public void Load()
    {   
        // > todo con  y catch:?
        
        // [REABILITAR]Console.Write("What is the file name? ");
        // [REABILITAR]string fileName = Console.ReadLine();
        
        //'fileName' se lo paso directamente para pruebas
        using var reader = new StreamReader("mat.txt");
        string linea = "";
        
        while((linea = reader.ReadLine()) != null)
        {   
            string [] colums = linea.Split('|','-','/');
            
            //Mientras menos lineas mejor:
            //      1.o almaceno todo en lista?
            //      2. y luego recorro con bucle?

            string type = colums[0];
            string completed = colums[1];
            string name = colums[2];
            string description = colums[3];
            string points = colums[4];
            try
            {
                string timescompleted = colums[5];
                string timesRequired = colums[6];
            }catch{continue;}
            
            
            //1. Aca adentro puedo poner hacer los If statements para 
            //que reconosca qe tipo de objeto crear con esa informacion
            
            //2. dentro del if statements correcto llamo a la funcion para
            //agregar informacion obtenida de archivo txt

            //3. Necesitaria dividir en columnas tambien a '_name' '_description'
            //'points'

            //4. puedo hacer que Split('|','-') divida con estos dos caracteres
            //y el format texto que aparesca asi:
            //      
            //      Variables:     
            //      [type]             [name]      [description]     [points]  [completed:bool] 
            //    SimpleGoal| [ ] Run a marathon - Complete a race - 1000      | False        
            //      
        }   
    }

    public void ReadIdList()
    {
        //1. almaceno numeros en lista
        //2. creo objetos usando esa lista
    }
    public void Display(){}
}

/*

*/