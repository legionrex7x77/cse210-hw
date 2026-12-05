using System;

public class RepeatingGoal : Goal
{
    public RepeatingGoal(string name, string description, int points)
        : base(name, description, points)
    {
    }

    public override int RecordEvent()
    {
        return GetPoints();
    }

    public override bool IsComplete()
    {
        return false;
    }

    public override string GetStringRepresentation()
    {
        return $"RepeatingGoal:{GetShortName()},{GetDescription()},{GetPoints()}";
    }
}