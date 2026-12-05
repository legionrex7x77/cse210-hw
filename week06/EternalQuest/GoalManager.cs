using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals;
    private int _score;

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }

    private string GetRankTitle()
    {
        int level = (_score / 500) + 1;
        if (level < 3)
        {
            return $"Level {level} Seeker";
        }
        if (level < 6)
        {
            return $"Level {level} Quest Builder";
        }
        return $"Level {level} Eternal Champion";
    }

    public void DisplayPlayerInfo()
    {
        Console.WriteLine($"\nYou have {_score} points. ({GetRankTitle()})");
    }

    public void ListGoalNames()
    {
        Console.WriteLine("\nThe goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetShortName()}");
        }
    }

    public void ListGoalDetails()
    {
        Console.WriteLine("\nThe goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    public void CreateGoal()
    {
        Console.WriteLine("\nThe types of Goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Repeating Goal");
        Console.WriteLine("  3. Checklist Goal");
        Console.Write("Which type of goal would you like to create? ");
        string typeChoice = Console.ReadLine()?.Trim() ?? "";

        Console.Write("What is the name of your goal? ");
        string name = Console.ReadLine() ?? "";

        Console.Write("What is a short description of it? ");
        string description = Console.ReadLine() ?? "";

        Console.Write("What is the amount of points associated with this goal? ");
        int points = ReadInt();

        if (typeChoice == "1")
        {
            _goals.Add(new SimpleGoal(name, description, points));
        }
        else if (typeChoice == "2")
        {
            _goals.Add(new RepeatingGoal(name, description, points));
        }
        else if (typeChoice == "3")
        {
            Console.Write("How many times does this goal need to be accomplished for a bonus? ");
            int target = ReadInt();

            Console.Write("What is the bonus for accomplishing it that many times? ");
            int bonus = ReadInt();

            _goals.Add(new ChecklistGoal(name, description, points, target, bonus));
        }
        else
        {
            Console.WriteLine("Invalid goal type. Goal was not created.");
        }
    }

    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("\nNo goals available yet. Create a goal first.");
            return;
        }

        ListGoalNames();
        Console.Write("Which goal did you accomplish? ");
        int index = ReadInt() - 1;

        if (index >= 0 && index < _goals.Count)
        {
            Goal selectedGoal = _goals[index];
            int earnedPoints = selectedGoal.RecordEvent();
            _score += earnedPoints;

            Console.WriteLine($"\nCongratulations! You have earned {earnedPoints} points!");
            Console.WriteLine($"You now have {_score} points. ({GetRankTitle()})");
        }
        else
        {
            Console.WriteLine("Invalid goal selection.");
        }
    }

    public void SaveGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine()?.Trim() ?? "";
        if (string.IsNullOrEmpty(filename))
        {
            Console.WriteLine("Filename cannot be empty.");
            return;
        }

        using (StreamWriter outputFile = new StreamWriter(filename))
        {
            outputFile.WriteLine(_score);
            foreach (Goal goal in _goals)
            {
                outputFile.WriteLine(goal.GetStringRepresentation());
            }
        }
        Console.WriteLine("Goals saved successfully.");
    }

    public void LoadGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine()?.Trim() ?? "";
        if (!File.Exists(filename))
        {
            Console.WriteLine("File not found.");
            return;
        }

        string[] lines = File.ReadAllLines(filename);
        if (lines.Length == 0)
        {
            Console.WriteLine("File is empty.");
            return;
        }

        List<Goal> loadedGoals = new List<Goal>();
        int loadedScore = 0;
        int.TryParse(lines[0], out loadedScore);

        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i];
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            string[] typeAndData = line.Split(':', 2);
            if (typeAndData.Length != 2)
            {
                continue;
            }

            string goalType = typeAndData[0];
            string[] parts = typeAndData[1].Split(',');

            if (goalType == "SimpleGoal" && parts.Length >= 4)
            {
                string name = parts[0];
                string description = parts[1];
                int points = int.Parse(parts[2]);
                bool isComplete = bool.Parse(parts[3]);
                loadedGoals.Add(new SimpleGoal(name, description, points, isComplete));
            }
            else if (goalType == "RepeatingGoal" && parts.Length >= 3)
            {
                string name = parts[0];
                string description = parts[1];
                int points = int.Parse(parts[2]);
                loadedGoals.Add(new RepeatingGoal(name, description, points));
            }
            else if (goalType == "ChecklistGoal" && parts.Length >= 6)
            {
                string name = parts[0];
                string description = parts[1];
                int points = int.Parse(parts[2]);
                int bonus = int.Parse(parts[3]);
                int target = int.Parse(parts[4]);
                int amountCompleted = int.Parse(parts[5]);
                loadedGoals.Add(new ChecklistGoal(name, description, points, target, bonus, amountCompleted));
            }
        }

        _score = loadedScore;
        _goals = loadedGoals;
        Console.WriteLine("Goals loaded successfully.");
    }

    private int ReadInt()
    {
        int value;
        while (!int.TryParse(Console.ReadLine(), out value))
        {
            Console.Write("Please enter a valid number: ");
        }
        return value;
    }

    public void Start()
    {
        string choice = "";
        while (choice != "6")
        {
            DisplayPlayerInfo();
            Console.WriteLine("\nMenu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");
            Console.Write("Select a choice from the menu: ");
            choice = Console.ReadLine()?.Trim() ?? "";

            if (choice == "1")
            {
                CreateGoal();
            }
            else if (choice == "2")
            {
                ListGoalDetails();
            }
            else if (choice == "3")
            {
                SaveGoals();
            }
            else if (choice == "4")
            {
                LoadGoals();
            }
            else if (choice == "5")
            {
                RecordEvent();
            }
        }
    }
}