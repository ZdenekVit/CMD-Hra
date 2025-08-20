using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hra
{
    public class Backpack
    {
        List<Item> Stuff;
        public Backpack() 
        {
            Stuff= new List<Item>();
        }

        public void Add(Item item)
        {
            Stuff.Add(item);
        }
        public void Remove(Item item)
        {
            Stuff.Remove(item);
        }
        public void UseWeapon(int choice, Enemy target)
        {
            Item Temp = Stuff[choice -= 1];
            while(Temp is Potion)
            {
                choice++;
                Temp = Stuff[choice];
            }
            Weapon Tempo = (Weapon)Stuff[choice];
            target.health -= Tempo.dmg;
            
        }
        public Item Find(int find)
        {
            Item item = Stuff[find -= 1];
            return item;
        }
        public void ShowWeapons()
        {
            int a = 1;
            foreach (Item item in Stuff)
            {
                if(item is Weapon)
                {
                    Console.WriteLine(a + ". " + item.ItemName + " DMG +" + (item as Weapon).dmg);
                    a++;
                }
                else
                {

                }
            }
        }
        public void Show()
        {
            int a = 1;
            foreach (Item item in Stuff)
            {
                Console.WriteLine(a + ". " + item.ItemName);
                a++;
            }
        }
    }
}
