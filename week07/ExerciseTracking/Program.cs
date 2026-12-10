class Program
{
    static void Main()
    {
        Activity[] activities = new Activity[3];
        activities[0] = new Running(DateTime.Now, 30, 4.8);
        activities[1] = new Cycling(DateTime.Now, 60, 20);
        activities[2] = new Swimming(DateTime.Now, 40, 30);

        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.Summary());
        }
    }
}