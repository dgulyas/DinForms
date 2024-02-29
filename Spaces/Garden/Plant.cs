using Microsoft.Xna.Framework;

namespace HoleGame.Spaces.Garden
{
    internal class Plant
    {
        //Players can plant a plant for a certain amount of worth.
        //After a while it'll be grown and they get a return on what they spent.
        //Like a GIC!

        public float Progress; //How much it has grown
        public int Goal; //How much it needs to grow
        public int Worth; //How much was spent

        public Vector2 Position;
        public Color Color;
    }
}
