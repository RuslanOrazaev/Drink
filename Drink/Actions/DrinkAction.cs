using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Drink.Actions
{
    public abstract class DrinkAction : IManagerAble
    {
        public string Id {get; set;}
        public string Name { get; set;}
        public DrinkAction ( string id, string name)
        {
            Id = id;
            Name = name;
        }
        public void Execute(Drink drink) { }

        public bool Add(DrinkAction action)
        {
            if (action == null)
                return false;
            action.Add(this);
            return true;
        }


    }
}
