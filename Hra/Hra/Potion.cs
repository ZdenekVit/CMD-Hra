using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hra
{
    public class Potion : Item
    {
        string effect;
        public Potion(string _ItemName, string _effect) : base(_ItemName)
        {
            effect= _effect;
        }

        public static void consume(Item potion,Hero hero)
        {
            if((potion as Potion).effect== "DmgUp") 
            {
                Console.WriteLine("You drank a potion of strength");
                hero.attack += 5;
                Console.ReadKey();
            }if((potion as Potion).effect == "HpUp")
            {
                Console.WriteLine("You drank a potion of health");
                hero.health += 10;
                Console.ReadKey();
            }
            
        }
    }
}
