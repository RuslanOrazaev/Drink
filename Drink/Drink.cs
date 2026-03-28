using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Drink.Actions;

namespace Drink
{
    public class Drink
    {
        public List<IManagerAble> Elements = new List<IManagerAble>();

        public Drink(List<IManagerAble> elements)
        {
            Elements = elements;
        }
        public void Prepare()
        {
            foreach(var item in Elements)
            {
                if (item is DrinkAction action)
                {
                    action.Execute(this);
                }
            }
        }
    }
}
