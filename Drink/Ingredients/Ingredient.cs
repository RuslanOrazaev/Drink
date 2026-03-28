using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Drink.Classes
{
    public abstract class Ingredients : IManagerAble
    {
        public int NetMass { get; set; }
        public Ingredients(int netMass)
        {
            NetMass = netMass;
        }
    }
}
