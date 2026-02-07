using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
     public class Humanoid
    {
        protected string Id { get; set; }
        public string Name { get; set; }

        public Humanoid(string id, string name) 
        {
            Id = id;
            Name = name;
        }   
        public virtual void walk()
        {

            Console.WriteLine($"Name: {Name} with Id: {Id} can walk");

        }

         
    }
}
