using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp6
{
    internal class GameItem
    {
        private int id;
        private string name;
        private int value;
        public int Id
        { get { return id; } }
        public string Name
        { get { return name; } }
        public int Value
        { get { return value; } }
        public GameItem(int id, string name, int value)
        {
            this.id = id;
            this.name = name;
            this.value = value;
        }
    }
}
