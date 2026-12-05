public class SimpleGoal: Goal
{
    // 1. Establece objetivos sencillos que puedan marcarse como completados y que aporten algún valor al usuario.
    // Por ejemplo, si corres un maratón, obtienes 1000 puntos.

    public SimpleGoal()
    {
        
    }

    //COMO CAMBIA LO QE RECIBE EN CADA CLASE , LO SACARIA DE CLASE BASE
    //Y SOLO LA DEJO ACA

    //con el extra Menu lo saco de la clase base y lo hago privado, solo 
    //uso register dentro de metodo ExtraMenu()
    //HAGO PRIVADO ESTE METODO REGISTRER()
    
    
    //Cambiar nombre 'ExtraMenu()'
    public override void ExtraMenu()
    {
        Console.Write("What is the name of your goal? ");
        string name = Console.ReadLine(); 

        Console.Write("What is a short description of it? ");
        string description = Console.ReadLine(); 
        
        Console.Write("What is the amount of points associated with his goal? ");
        string goalPoints = Console.ReadLine(); 

        _name = name;
        _description = description;
        _goalPoints = int.Parse(goalPoints);
    }
    public override string Display()
    {
        return $"SimpleGoal | [{IsCompleted()}] - {_name} - ({_description}) - {_goalPoints}";
    }
    public override void Load()
    {
        
    }

}