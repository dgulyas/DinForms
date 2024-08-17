using HoleGame.Spaces;
using System.Collections.Generic;
using ThemisEngine;
using ThemisEngine.Enums;

namespace HoleGame.State
{
    //This holds the state that is shared between the different spaces.
    //This is the class that's written to file to save the game.
    public class GameState
    {
        public int Worth { get; set; }
        public Dictionary<SpaceID, ISpace> Spaces = [];
        public SpaceID ActiveSpace = SpaceID.Nexus;
        public SpaceID? NextActiveSpace = null;

        public GameState()
        {
            Worth = 0;
        }
    }
}
