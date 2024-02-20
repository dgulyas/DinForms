using HoleGame.Spaces;
using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace HoleGame.Shared
{
    //This holds the state that is shared between the different spaces.
    //This is the class that's written to file to save the game.
    public class GameState(Vector2 screenSize)
    {
        public int Worth = 0;
        public Vector2 ScreenSize = screenSize;
        public Dictionary<SpaceNames, ISpace> Spaces = [];
    }
}
