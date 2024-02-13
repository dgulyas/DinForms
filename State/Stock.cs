using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoleGame.State
{
    public class Stock
    {
        public string Name;
        public int Owned;
        public Func<int, int> Cost;

        public Stock(string name, Func<int, int> cost)
        {
            Name = name;
            Cost = cost;
            Owned = 0;
        }
    }
}
