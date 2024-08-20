using HoleGame.Spaces;
using System.Collections.Generic;
using ThemisEngine;

namespace HoleGame.State
{
    //This holds the state that is shared between the different spaces.
    //This is the class that's written to file to save the game.
    public class GameState
    {
        public int Worth { get; set; }
        //public Dictionary<string, ISpace> Spaces = [];
        //public string ActiveSpace = "Nexus";
        //public string NextActiveSpace = null;

        public GameState()
        {
            Worth = 0;
        }
    }
}
