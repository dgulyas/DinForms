using Microsoft.Xna.Framework;

namespace HoleGame.State
{
    //This holds the state that is shared between the different spaces.
    public class GlobalState
    {
        public int Worth = 0;
        public Vector2 ScreenSize;

        public GlobalState(Vector2 screenSize)
        {
            ScreenSize = screenSize;
        }
    }
}
