using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp6
{
    internal class Achievement
    {
        private int id;
        private string name;
        private string description;
        private bool isUnlocked;

        public int Id
            { get { return id; } }
        public string Name
            { get { return name; } }
        public string Description
            { get { return description; } }
        public bool IsUnlocked
            { get { return isUnlocked; } }
        public Achievement(int id, string name, string description)
        {
            this.id = id;
            this.name = name;
            this.description = description;
            this.isUnlocked = false;
        }
        public void Unlock()
        { this.isUnlocked = true; }

    }
}
