using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class Player : Humanoid
    {
        
       // private int experience;
        public int Experience {  get; set; }

        public Player(string id, string name, int experience) : base(id, name)
        {
            Id = "player_"+id;
            Name = name;
            Experience = experience;
        }

        public void fly()
        {
            Console.WriteLine($"The player {Name} with Id: {Id} has the ability to fly");
        }

        public override void walk()
        {
            
            Console.WriteLine("methode walk modified dans la derived class Player");
        }

     

    }

 
}
