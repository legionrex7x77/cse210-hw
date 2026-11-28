using System;

public class BreathingActivity : Activity
{
    public BreathingActivity()
        : base(
            "Breathing Activity",
            "This activity will help you relax by walking your through breathing in and out slowly. Clear your mind and focus on your breathing.")
    {
    }

    public void Run()
    {
        DisplayStartingMessage();

        DateTime endTime = DateTime.Now.AddSeconds(GetDuration());
        bool breatheIn = true;

        while (DateTime.Now < endTime)
        {
            DateTime now = DateTime.Now;
            int remainingSeconds = (int)Math.Ceiling((endTime - now).TotalSeconds);
            if (remainingSeconds <= 0)
            {
                break;
            }

            int cycleSeconds = Math.Min(4, remainingSeconds);
            if (breatheIn)
            {
                Console.Write("\nBreathe in... ");
            }
            else
            {
                Console.Write("\nNow breathe out... ");
            }

            ShowCountdown(cycleSeconds);
            Console.WriteLine();
            breatheIn = !breatheIn;
        }

        DisplayEndingMessage();
    }
}