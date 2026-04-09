using Drink.Actions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Drink.Actions
{
    public class AddIngredient : DrinkAction
    {
        public override void Execute()
        {
            Console.WriteLine("Добавляем ");
            base.Execute();
        }
        public override string ToString() => "Добавление";
    }
}
