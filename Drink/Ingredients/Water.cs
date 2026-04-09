using Drink.Ingredients;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Drink.Classes
{
    public class Water : DrinkIngredients
    {
        public override string Name { get; set; } = "вода";
        public override int NetMass { get; set; }

        public Water(int milliliters)
        =>
            NetMass = milliliters;

    }
}
