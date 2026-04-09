using Drink.Ingredients;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Drink.Classes
{
    public class Milk : DrinkIngredients
    {
        public override string Name { get; set; } = "молоко";
        public override int NetMass { get; set; }

        public Milk(int milliliters)
        =>
            NetMass = milliliters;
        
    }
}
