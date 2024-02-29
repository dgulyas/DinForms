using HoleGame.Spaces;
using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace HoleGame.State
{
    //This holds the state that is shared between the different spaces.
    //This is the class that's written to file to save the game.
    public class GameState
    {
        public int Worth { get; set; }
        public Vector2 ScreenSize; //TODO: Move to Resources class
        public Dictionary<SpaceNames, ISpace> Spaces = [];

        public GameState(Vector2 screenSize)
        {
            ScreenSize = screenSize;
            Worth = 0;
        }
    }
}
