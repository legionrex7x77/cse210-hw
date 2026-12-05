using System;

// Exceeding Requirements:
// 1. Added a dynamic level and quest rank system (based on accumulated score)
//    displayed alongside the player's current points.
// 2. Added input validation helper logic so non-numeric menu or number entries
//    do not crash the program.

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}