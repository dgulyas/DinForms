using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace HoleGame
{
    public class Resources
    {
        public static SpriteFont Font;
        public static Texture2D Circle;
        public static Texture2D Square;

        public static Color DefaultBackgroundColor = Color.Black;
        public static Color DefaultColor = Color.Orange;

        public static void LoadAssets(ContentManager CM)
        {
            Font = CM.Load<SpriteFont>("Font1");
            Circle = CM.Load<Texture2D>("Circle");
            Square = CM.Load<Texture2D>("Square");
        }
    }
}
