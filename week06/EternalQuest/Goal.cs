public abstract class Goal
{
    protected string _name;
    protected string _description;
    protected int? _points;
    protected bool _completed;
    protected static int? _pointsEarned = 0;
    

    public abstract void Register( string completed, string name, string description, int? points, int? timescompleted, int? timesRequired, int? bonusPoints);

    public abstract void ExtraMenu(int goalType);
   
    public abstract void RecordEvent();

    public abstract string Display();
    
    public abstract string Serialize();


    public static int? GetPoints()
    {
        return _pointsEarned;
    }


    // To restore the score when loading the file.
    public static void SetPoints(int points)
    {
        _pointsEarned = points;
    }


    // way to add points (used by each class's RecordEvent).
    protected static void AddPoints(int? points)
    {
        _pointsEarned += points;
    }


    // Level based on score.
    public static string GetLevel()
    {
        string[] titles = { "Novice", "Apprentice", "Adventurer", "Hero", "Champion", "Legend" };
        int level = Math.Max(0, _pointsEarned ?? 0) / 500;
        return $"Level {level + 1} - {titles[Math.Min(level, titles.Length - 1)]}";
    }


    protected string IsCompleted(bool completed)
    {   
        if(!_completed) return " ";
        else
        {
            return "X";
        }
    }
}