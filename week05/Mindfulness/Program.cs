// Creativity: I added a session tracker. The base Activity class keeps static 
// counters for total sessions and total seconds, updated every time an 
// activity ends. The menu displays these stats each time it loads.

using System;

/*
Athor: Matias Baez

Purpose: help users reduce stress and practice mindfulness
*/
class Program
{
    static void Main(string[] args)
    {
       Main main = new Main();
       main.Run();
    }
}