using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp6
{
    internal class ExperienceSystem
    {
        private int currentExp;
        private int currentLevel = 1;
        private int expToNextLevel;

        public int CurrentExp
            { get { return currentExp; } }
        public int CurrentLevel
            { get { return currentLevel; } }
        public int ExpToNextLevel
            { get { return expToNextLevel; } }

        public ExperienceSystem()
        {
            expToNextLevel = 100 * currentLevel * currentLevel;
        }
        public void AddExperience(int exp)
        {
            if (exp < 0) { Console.WriteLine("Ошибка: отрицательный опыт"); }
            else { this.currentExp += exp; }
            while (currentExp - expToNextLevel >= 0) {currentExp -= expToNextLevel; currentLevel += 1; expToNextLevel = 100 * currentLevel * currentLevel; ; Console.WriteLine("Уровень повышен"); }
        }
        public void GetProgress()
        { Console.WriteLine($"Уровень: {currentLevel}, {expToNextLevel - currentExp} опыта до следующего повышения уровня"); }
    }
}
