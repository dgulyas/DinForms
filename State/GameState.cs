using HoleGame.Spaces;
using System.Collections.Generic;

namespace HoleGame.State
{
    //This holds the state that is shared between the different spaces.
    //This is the class that's written to file to save the game.
    public class GameState
    {
        public int Worth { get; set; }
        public Dictionary<SpaceNames, ISpace> Spaces = [];

        public GameState()
        {
            Worth = 0;
        }
    }
}
