using Drink.Ingredients;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Drink.Classes
{
    public class CoffeeBean : DrinkIngredients
    {
        public override string Name { get; set; } = "кофейные зерна";
        public override int NetMass { get; set; }

        public CoffeeBean(int milligramm)
        =>
            NetMass = milligramm;

    }
}
