using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ConsoleApp1
{
    /*  enum DangerLevel
     { 
         High,
         Moderate,
         Low
     }*/

    public class Enemy : Humanoid
    {
        public string DangerLevel { get; set; } // High, moderate or low

        public Enemy(string id, string name, string dangerLevel) : base(id, name)
        {
            Id = "enemy_"+id;
            Name = name;
            DangerLevel = dangerLevel;
        }
        

        public void swim()
        {
            Console.WriteLine($"The enemy {Name} with Id: {Id} has the ability to swim");
        }
    }
}
