/*  Creativity:
    . Level System: Users level up based on their score and earn titles (Novice, Apprentice, Adventurer, Hero, Champion, Legend).
    . NegativeGoal: A goal for bad habits that deducts points whenever recorded.
*/

/* 
  .In the base class 'Goal', the GetLevel() function on line 38 uses logic similar to something 
  I learned in a Unity game development course a few years ago, where a progress bar filled up as food was being cooked.
  
  Link: https://www.youtube.com/watch?v=AmGSEH7QcDg 
*/

using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello! This is the EternalQuest Project.");

        GoalTracker goalTracker = new GoalTracker();

        bool isRunning = true;
        while(isRunning)
        {   
            Console.WriteLine("");
            Console.WriteLine($"You have {Goal.GetPoints()} points. ({Goal.GetLevel()})");
            Console.WriteLine("");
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
                goalTracker.RecordEvent();
            }
            if(response == "6")
            {
                isRunning = false;
            }
        }
    }
}