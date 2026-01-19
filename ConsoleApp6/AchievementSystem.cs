using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp6
{
    internal class AchievementSystem
    {
        List<Achievement> achievements = new List<Achievement>();
        public AchievementSystem() { }
        public void AddAchievement(Achievement achievement)
        { achievements.Add(achievement); }
        public bool UnlockAchievement(int achievementId)
        { foreach (var achievement in achievements) { if (achievement.Id == achievementId) { achievement.Unlock(); Console.WriteLine("Достижение разблокировано"); return true; } }
            return false;
        }
        public string GetAchievement(int achievementId)
        {
           for (int i = 0; i < achievements.Count; i++)
            {
                if (achievements[i].Id == achievementId) { return "найдено"; }
            }
           return null;
        }
        public int GetUnlockedCount()
        {
            int acount = 0;
            foreach (var achievement in achievements) { if (achievement.IsUnlocked == true) { acount++; } }
            return acount;
        }
        public void GetAllUnlocked()
        {
            Console.WriteLine("Разблокированные достижения:");
            foreach (var achievement in achievements) { if (achievement.IsUnlocked == true) { Console.WriteLine(achievement.Name); } }
        }
        public string GetProgress()
        { return $"Разблокировано {this.GetUnlockedCount()} из {achievements.Count} достижений";}
    }
}
