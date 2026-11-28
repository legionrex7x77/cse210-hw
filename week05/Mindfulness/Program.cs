using System;

// Exceeding Requirements:
// 1. Prompts and reflection questions are drawn without repeating until all items
//    in the current cycle have been used, then automatically reshuffled for longer sessions.
// 2. Session activity counts are tracked during runtime and displayed in the menu.
// 3. Input validation guards against non-positive or non-numeric session durations.

class Program
{
    static void Main(string[] args)
    {
        int breathingCount = 0;
        int reflectingCount = 0;
        int listingCount = 0;
        string choice = "";

        while (choice != "4")
        {
            Console.Clear();
            Console.WriteLine("Menu Options:");
            Console.WriteLine($"  1. Start breathing activity (Completed: {breathingCount})");
            Console.WriteLine($"  2. Start reflecting activity (Completed: {reflectingCount})");
            Console.WriteLine($"  3. Start listing activity (Completed: {listingCount})");
            Console.WriteLine("  4. Quit");
            Console.Write("Select a choice from the menu: ");
            choice = Console.ReadLine()?.Trim() ?? "";

            if (choice == "1")
            {
                BreathingActivity breathing = new BreathingActivity();
                breathing.Run();
                breathingCount++;
            }
            else if (choice == "2")
            {
                ReflectingActivity reflecting = new ReflectingActivity();
                reflecting.Run();
                reflectingCount++;
            }
            else if (choice == "3")
            {
                ListingActivity listing = new ListingActivity();
                listing.Run();
                listingCount++;
            }
        }
    }
}