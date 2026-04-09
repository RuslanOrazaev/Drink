using Drink.Actions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Drink.Action
{
    public class Boil : DrinkAction
    {
        public override void Execute()
        {
            Console.WriteLine("Кипятим ");
            base.Execute();
        }
        public override string ToString() => "Кипятим";
    }
}
