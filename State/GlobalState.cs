using HoleGame.State.Spaces;
using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace HoleGame.State
{
    //This holds the state that is shared between the different spaces.
    public class GlobalState(Vector2 screenSize)
    {
        public int Worth = 0;
        public Vector2 ScreenSize = screenSize;
        public Dictionary<SpaceNames, ISpace> Spaces = [];
    }

    public enum SpaceNames
    {
        Nexus,
        BirthRoom,
        StockMarket
    }
}
