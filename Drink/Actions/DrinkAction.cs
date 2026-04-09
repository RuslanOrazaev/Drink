using Drink.Classes;
using Drink.Ingredients;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Drink.Actions
{
    public abstract class DrinkAction : IElement
    {
        protected readonly List<IElement> elements = new List<IElement>();

        public void Add(IElement element)
        {
            elements.Add(element);
        }
        public void Remove(IElement element)
        {
            elements.Remove(element);
        }

        public virtual void Execute()
        {
            foreach (var element in elements)
            {
                switch (element)
                {
                    case DrinkAction action:
                        action.Execute();
                        break;
                    case DrinkIngredients ingredient:
                        Console.WriteLine($"Берем {ingredient.Name}");
                        break;
                }
            }
        }

        public List<IElement> GetAllIngredients()
        {
            var _elements = new List<IElement>();
            foreach (var element in _elements)
            {
                switch (element)
                {
                    case DrinkIngredients ingredient:
                        _elements.Add(ingredient);
                        break;
                    case DrinkAction action:
                        _elements.AddRange(action.GetAllIngredients());
                        break;
                }
            }
            return _elements;
        }

        public void ListElements(int indent = 0)
        {
            foreach (var element in elements)
            {
                if (element is DrinkIngredients ing)
                    Console.WriteLine(new string(' ', indent) + "- " + ing.Name);
                else if (element is DrinkAction act)
                {
                    Console.WriteLine(new string(' ', indent) + act.GetType().Name);
                    act.ListElements(indent + 2);
                }
            }
        }
    }
                                                                                                                                                 
}






