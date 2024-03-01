using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace HoleGame.Common
{
    public class Text
    {
        public string TextString;
        public Color Color = Resources.DefaultColor;
        public Vector2 Position;
        public string FormatString;
        public SpriteFont Font = Resources.Font;
        public float Scale = 1;

        public void Draw(SpriteBatch sb)
        {
            sb.DrawString(Font, TextString, Position, Color, 0, Vector2.Zero, Scale, SpriteEffects.None, 0);
        }

        public void FormatUpdate(params string[] values)
        {
            TextString = string.Format(FormatString, values);
        }

        public Vector2 TextSize => Font.MeasureString(TextString) * Scale;

        public void CenterHorizontally(int xCoord)
        {
            Position.X = xCoord - TextSize.X / 2;
        }
    }
}
