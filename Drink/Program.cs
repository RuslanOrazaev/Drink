using Drink.Action;
using Drink.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Drink
{
    public class Program
    {
        static void Main(string[] args)
        {
            var app = new DrinkManager();
            app.Run();
        }
    }
}
