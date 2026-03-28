using Drink.Actions;
using Drink.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Drink
{
    public interface IManagerAble
    {
        public interface List<DrinkAction> AllActions = new List<DrinkAction>();
        bool Add();
        bool Remove();
        bool Find();
        bool GetName();

    }
}
