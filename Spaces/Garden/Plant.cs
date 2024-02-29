using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoleGame.Spaces.Garden
{
    internal class Plant
    {
        //Players can plant a plant for a certain amount of worth.
        //After a while it'll be grown and they get a return on what they spent.
        //Like a GIC!

        public int Progress; //How much it has grown
        public int Goal; //How much it needs to grow
        public int Worth; //How much was spent
    }
}
