using Drink.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Drink.Ingredients
{
    public abstract class DrinkIngredients : IElement
    {
        public abstract string Name { get; set; }
        public abstract int NetMass { get; set; }
        protected DrinkIngredients()
        {
        }
    }
}
