using Drink.Actions;
using Drink.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Drink
{
    public class Drink
    {
        public string Name { get; set; }
        public DrinkAction RootAction { get; }

        public Drink(string name, DrinkAction root)
        {
            Name = name;
            RootAction = root;
        }

        public void Make() => RootAction.Execute();

        public List<IElement> GetIngredients() => RootAction.GetAllIngredients();

        public void ShowRecipe()
        {
            Console.WriteLine($"\nРецепт напитка: {Name}");
            RootAction.ListElements();
        }
    }
}
