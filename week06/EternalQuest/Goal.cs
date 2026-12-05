public class Goal
{
   /*
    DATOS:

    -name 
    _description va pa ra todos

    variables extra qe necesita EternalGoal y ChecklistGoal
    las pongo independientement en cada clase``
    pero a la vez esta dos clases heredan _name y _description
   */

    //Convertir clase a Abstract y a funciones qe lo necesiten

    // 'protected' O lo cambiio a getter ?
    
    protected string _name;
    protected string _description;
    protected int _goalPoints;
    private bool _completed;
    

    protected int _goaldId;

    public Goal()
    {
        
    }
    public virtual void CreateGoal(Goal goal){}
    public virtual void ListGoals(){}//BORRAR
    
    public string IsCompleted()
    {   
        if(!_completed) return "X";
        else
        {
            return "O";
        }
    }
    public virtual void ExtraMenu()
    {
        
    }
    //registrar qe se completo objetivo/ o dependiendo qe objetivo sea
    //varia funcion de cada tipo
    //revisar nombre "Completed"
    public virtual void RecordEvent(){}

    //SCORE + (informacion necesaria en consola)
    //POR ESTO: COVERTIR A ABSTRACR?
    //COMO NO USO LOS CUERPOS DE NINGUNO
    public virtual string Display()
    {
        return "";
    }  
  
   public virtual void Load(){}
}