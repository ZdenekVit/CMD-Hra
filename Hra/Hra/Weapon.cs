using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hra
{
    public class Weapon : Item
    {
        public int dmg;
        public Weapon(int _dmg,string _ItemName): base(_ItemName)
        {
            dmg = _dmg;
        }
    }
}
