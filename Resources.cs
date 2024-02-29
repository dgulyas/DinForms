using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace HoleGame
{
    public class Resources
    {
        public SpriteFont Font;
        public Texture2D Circle;
        public Texture2D Square;

        public Color DefaultBackgroundColor = Color.Black;
        public Color DefaultColor = Color.Orange;

        public void LoadAssets(ContentManager CM)
        {
            Font = CM.Load<SpriteFont>("Font1");
            Circle = CM.Load<Texture2D>("Circle");
            Square = CM.Load<Texture2D>("Square");
        }
    }
}
