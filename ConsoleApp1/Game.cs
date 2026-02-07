using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class Game
    {
        public void Character(Humanoid h)
        {
            Player HumanoidPlayer = (Player)h;

            HumanoidPlayer.fly();
            
            Console.WriteLine($"character name: {h.Name}");
            
          
        }

    }


}
