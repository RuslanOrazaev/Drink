using Drink.Actions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Drink.Action
{
    public class Mix : DrinkAction
    {
        public override void Execute()
        {
            Console.WriteLine("Смешиваем");
            base.Execute();
        }
    }
}
