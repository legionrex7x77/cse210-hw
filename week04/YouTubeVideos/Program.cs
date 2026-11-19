using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Video> videos = new List<Video>();

        Video video1 = new Video("10 Ways to Brew Better Pour-Over Coffee", "Morning Brew Lab", 615);
        video1.AddComment(new Comment("CarlosM", "That gooseneck kettle tip made a huge difference."));
        video1.AddComment(new Comment("HannahR", "What grind size do you recommend for light roasts?"));
        video1.AddComment(new Comment("DevonK", "Clean setup and easy to follow."));
        video1.AddComment(new Comment("PriyaS", "Tried this at 6 AM today—super smooth."));
        videos.Add(video1);

        Video video2 = new Video("Building a Small Backyard Solar Shed", "OffGrid Maker", 1140);
        video2.AddComment(new Comment("TobyW", "Great breakdown of the wiring layout."));
        video2.AddComment(new Comment("ElenaG", "How many amp-hours is your battery bank?"));
        video2.AddComment(new Comment("SamirP", "Subbed for the next update."));
        videos.Add(video2);

        Video video3 = new Video("Debugging C# Memory Leaks in .NET", "DevCraft", 890);
        video3.AddComment(new Comment("LucasB", "Clear explanation of object lifetimes."));
        video3.AddComment(new Comment("NadiaT", "Saved me two hours of guesswork today."));
        video3.AddComment(new Comment("OmarH", "Would love a follow-up on profiling tools."));
        video3.AddComment(new Comment("ClaireV", "Very helpful walkthrough."));
        videos.Add(video3);

        Video video4 = new Video("Beginner Acoustic Fingerpicking Exercises", "StringTheory", 540);
        video4.AddComment(new Comment("NoahC", "My pinky finally stays put on pattern two."));
        video4.AddComment(new Comment("MayaL", "Slowing down to 60 BPM really helps."));
        video4.AddComment(new Comment("EthanD", "Best practice routine I have found."));
        videos.Add(video4);

        foreach (Video video in videos)
        {
            video.DisplayVideoInfo();
        }
    }
}