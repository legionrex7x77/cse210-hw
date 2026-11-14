using System;

// Exceeding Requirements:
// 1. Implemented the stretch challenge to ensure that the random word picker 
//    only selects words that are not already hidden, preventing wasted iterations.
// 2. Used a pre-set scripture (Proverbs 3:5-6) utilizing the multiple verse constructor.

class Program
{
    static void Main(string[] args)
    {
        // Setup the reference using the verse range constructor
        Reference reference = new Reference("Proverbs", 3, 5, 6);
        string text = "Trust in the Lord with all thine heart and lean not unto thine own understanding";
        
        Scripture scripture = new Scripture(reference, text);

        string userInput = "";

        while (userInput != "quit")
        {
            Console.Clear();
            Console.WriteLine(scripture.GetDisplayText());
            Console.WriteLine();

            // Check if all words are hidden
            if (scripture.IsCompletelyHidden())
            {
                break;
            }

            Console.WriteLine("Press enter to continue or type 'quit' to finish:");
            userInput = Console.ReadLine().Trim().ToLower();

            if (userInput != "quit")
            {
                scripture.HideRandomWords(3); // Hides 3 random words per turn
            }
        }
    }
}