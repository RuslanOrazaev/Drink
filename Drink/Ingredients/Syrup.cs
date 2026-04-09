using Drink.Ingredients;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Drink.Classes
{
    public class Syrup : DrinkIngredients
    {
        public override string Name { get; set; } = "сироп";
        public override int NetMass { get; set; }

        public Syrup(int milliliters)
        =>
            NetMass = milliliters;

    }
}
