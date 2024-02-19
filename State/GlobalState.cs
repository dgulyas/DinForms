using HoleGame.State.Spaces;
using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace HoleGame.State
{
    //This holds the state that is shared between the different spaces.
    public class GlobalState
    {
        public int Worth = 0;
        public Vector2 ScreenSize;
        public Dictionary<SpaceNames, ISpace> Spaces = new Dictionary<SpaceNames, ISpace>();

        public GlobalState(Vector2 screenSize)
        {
            ScreenSize = screenSize;
        }
    }

    public enum SpaceNames
    {
        Nexus,
        BirthRoom,
        StockMarket
    }
}
