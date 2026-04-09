using Drink.Ingredients;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Drink.Classes
{
    public class Ice : DrinkIngredients
    {
        public override string Name { get; set; } = "лед";
        public override int NetMass { get; set; }

        public Ice(int milligramm)
        =>
            NetMass = milligramm;

    }
}
