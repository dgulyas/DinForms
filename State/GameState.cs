using HoleGame.Spaces;
using System.Collections.Generic;

namespace HoleGame.State
{
    //This holds the state that is shared between the different spaces.
    //This is the class that's written to file to save the game.
    public class GameState
    {
        public int Worth { get; set; }
        public Dictionary<Resources.SpaceID, ISpace> Spaces = [];
        public Resources.SpaceID ActiveSpace = Resources.SpaceID.Nexus;
        public Resources.SpaceID? NextActiveSpace = null;

        public GameState()
        {
            Worth = 0;
        }
    }
}
