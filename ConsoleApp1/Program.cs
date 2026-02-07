using ConsoleApp1;
using System.Reflection;


Player p = new Player("123x", "Superman", 100);

Enemy e = new Enemy("zQ43", "Super villain 1", "High");

/*p.fly();
p.walk();
Console.WriteLine("---------------------------------------");
e.swim();
e.walk();*/

//Humanoid character = new Humanoid("human54", "NPC 1");
Humanoid character = new Player("character Player", "NPC 1",2000); 

Game game = new Game();

game.Character(character);

//game.Character(e);
