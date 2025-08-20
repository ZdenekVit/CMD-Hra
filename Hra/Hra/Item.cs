using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hra
{
    public class Item
    {
        public string ItemName;

        public Item(string _ItemName) 
        {
            ItemName = _ItemName;
        }
        public void Found()
        {
            Console.WriteLine("You found a "+ItemName+"!");
            Console.ReadKey();
            Console.Clear();
        }
    }
}
