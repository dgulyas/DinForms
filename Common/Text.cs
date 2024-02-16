using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace HoleGame.Common
{
    public class Text
    {
        public string TextString;
        public Color Color;
        public Vector2 Position;
        public string FormatString;
        public SpriteFont Font;
        public float Scale; // TODO: Use this to scale text size in DrawString()

        public void Draw(SpriteBatch sb)
        {
            sb.DrawString(Font, TextString, Position, Color);
        }

        public void FormatUpdate(params string[] values)
        {
            TextString = string.Format(FormatString, values);
        }

        public Vector2 TextSize => Font.MeasureString(TextString);

    }
}
