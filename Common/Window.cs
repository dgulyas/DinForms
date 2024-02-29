using HoleGame.State;
using System.Collections.Generic;

namespace HoleGame.Common
{
    //TODO: Use this or delete this
    //I'm not sure if I want to have popup windows for things.
    public class Window(GameState gs)
    {
        public List<Text> Text = [];
        public List<Button> Buttons = [];
        public GameState gState = gs;
    }
}
