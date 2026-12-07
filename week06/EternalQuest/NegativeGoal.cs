
public class NegativeGoal : Goal
{
    public override void Register(string completed, string name, string description, int? points, int? timescompleted, int? timesRequired, int? bonusPoints)
    {
        _name = name;
        _description = description;
        _points = points;
    }


    public override void RecordEvent()
    {
        AddPoints(-_points);
        Console.WriteLine($"Perdiste {_points} puntos. A seguir intentando!");
    }


    public override void ExtraMenu(int goalType)
    {
        Console.Write("What is the bad habit you want to avoid? ");
        string name = Console.ReadLine();

        Console.Write("What is a short description of it? ");
        string description = Console.ReadLine();

        Console.Write("How many points do you lose each time it happens? ");
        string goalPoints = Console.ReadLine();

        _name = name;
        _description = description;
        _points = int.Parse(goalPoints);
    }


    public override string Display()
    {
        return $"NegativeGoal | [ ] - {_name} - ({_description}) - Penalty: -{_points}";
    }

    public override string Serialize()
    {
        return $"NegativeGoal|{_completed}|{_name}|{_description}|{_points}|0|0|0";
    }
}