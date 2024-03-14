using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace HoleGame.Common
{
    public class Text : IPaintable, IUpdatable
    {
        //TODO: It would be great if a text could be given a point and then have one of
        //it's corners or middle of one of it's sides pinned to it.
        //So that as the text changes it stays there. Auto-centering text.

        public string TextString;
        public string FormatString;
        public Func<string> FormatValue;

        public SpriteFont Font = Resources.Font;
        public float Scale = 1;
        public Color Color = Resources.DefaultColor;

        public Vector2 Position;
        public Vector2 TextSize => Font.MeasureString(TextString) * Scale;
        public float Right => Position.X + TextSize.X;
        public float Bottom => Position.Y + TextSize.Y;

        public Text() { }

        public Text(Vector2 pos, string tString, string fString = null, string formatValues = null)
        {
            Position = pos;
            TextString = tString;
            FormatString = fString;
            if (FormatString != null && formatValues != null)
            {
                FormatUpdate(formatValues);
            }
        }

        public void Draw(SpriteBatch sb)
        {
            sb.DrawString(Font, TextString, Position, Color, 0, Vector2.Zero, Scale, SpriteEffects.None, 0);
        }

        public void FormatUpdate(params string[] values)
        {
            TextString = string.Format(FormatString, values);
        }

        public void CenterHorizontally(int xCoord)
        {
            Position.X = xCoord - TextSize.X / 2;
        }

        public void CenterVertically(int yCoord)
        {
            Position.Y = yCoord - TextSize.Y / 2;
        }

        public void Update(GameTime gameTime, Vector2? clickLocation)
        {
            if (FormatString != null && FormatValue != null)
            {
                TextString = string.Format(FormatString, FormatValue.Invoke());
            }
        }

        enum Anchor
        {
            UpperRight,
            LowerRight,
            UpperLeft,
            LowerLeft,
            MidTop,
            MidBottom,
            MidRight,
            MidLeft
        }

    }
}
