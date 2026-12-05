using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello World! This is the EternalQuest Project.");
        /*
            1. Establece objetivos sencillos que puedan marcarse como completados y que aporten algún valor al usuario.
            Por ejemplo, si corres un maratón, obtienes 1000 puntos.
            
            2. Establece metas eternas que nunca se dan por terminadas, pero que, cada vez que el usuario las registra, le aportan cierto valor.
            Por ejemplo, cada vez que lees las Escrituras, obtienes 100 puntos.
            
            3. Establece un objetivo tipo lista de verificación que deba cumplirse un número determinado de veces para darse por completado. Cada vez que el usuario registra este objetivo, obtiene una recompensa; al alcanzar la cantidad deseada, recibe además una bonificación adicional.
            Por ejemplo, si defines el objetivo de asistir al templo 10 veces, el usuario podría obtener 50 puntos por cada visita, más una bonificación de 500 puntos al completar la décima asistencia.

            4. Display the user's score.

            5. Permitir al usuario crear nuevos objetivos de cualquier tipo.

            6. Permitir al usuario registrar un evento (lo que significa que ha alcanzado un objetivo y debe recibir puntos).

            7. Muestra una lista de los objetivos. Esta lista debe indicar si cada objetivo se ha completado o no 
            (por ejemplo, [ ] frente a [X]) y, en el caso de los objetivos tipo lista de verificación, debe mostrar 
            cuántas veces se ha completado (por ejemplo, «Completado 2/5 veces»).

            8. Allow the user's goals and their current score to be saved and loaded.


            -Design Requirements

            1. Utiliza la herencia definiendo una clase independiente para cada tipo de actividad,
            junto con una clase base que contenga los atributos o comportamientos compartidos.

            2. Utiliza el polimorfismo haciendo que las clases derivadas sobrescriban los métodos
             de la clase base cuando sea apropiado.
    
            3. Sigue los principios de encapsulamiento y abstracción definiendo variables miembro privadas
            y agrupando los elementos relacionados en una misma clase.
        */

        GoalTracker goalTracker = new GoalTracker();

        /*
            -Una especie de funcion estatica qe se actualize
            antes de cada iteracion.
            
            'You have 0 points'

        */

        bool isRunning = true;
        while(isRunning)
        {
            Console.WriteLine("Menu options:");
            Console.WriteLine("  1. Create new Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");
            Console.Write(    "Select a choice from the menu: ");

            string response = Console.ReadLine();

           
          
            if(response == "1")
            {
                goalTracker.CreateNewGoal();
            }
            if(response == "2")
            {
                goalTracker.ListGoals();
            }
            if(response == "3")
            {
                goalTracker.Save();
            }
            if(response == "4")
            {
                goalTracker.Load();
            }
            if(response == "5")
            {
                
            }
            if(response == "6")
            {
                
            }

        }
    }
}