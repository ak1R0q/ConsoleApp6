using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp6
{
    internal class GameDataManager
    {
        private GameItem[] items = new GameItem[10];
        public GameDataManager() { }
        public GameItem FindItemByld(int id)
        {
            if (items.Length == 0) { Console.WriteLine("Массив пуст"); return null; }
            foreach (GameItem item in items) { if (item.Id == id) { return item; } }
            return null;
        }
        public Array FindItemsByValue(int minValue, int maxValue)
        {
            int icount = 0;
            foreach (GameItem item in items) {if (item.Value >= minValue && item.Value <= maxValue) {icount++;} }
            if (icount == 0) { return null; }
            GameItem[] rar = new GameItem[icount];
            icount = 0;
            foreach (GameItem item in items) {if (item.Value >= minValue && item.Value <= maxValue) { rar[icount] =  item; icount++;} }
            return rar;
        }
        public int GetMaxValue()
        {
            int a = int.MinValue;
            foreach (GameItem item in items) { if (item.Value > a) { a = item.Value; } }
            return a;
        }
        public int GetMinValue()
        {
            int a = int.MaxValue;
            foreach (GameItem item in items) { if (item.Value < a) { a = item.Value; } }
            return a;
        }
    }
}
