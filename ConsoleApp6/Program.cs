using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ExperienceSystem lol = new ExperienceSystem();
            lol.AddExperience(1000);
            lol.GetProgress();


            AchievementSystem system = new AchievementSystem();
            system.AddAchievement(new Achievement(1, "wdw", "cds"));
            system.AddAchievement(new Achievement(2, "vef", "ewqe"));
            system.UnlockAchievement(1);
            Console.WriteLine(system.GetProgress());
        }
    }
}
