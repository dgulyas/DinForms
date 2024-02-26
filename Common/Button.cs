using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace HoleGame.Common
{
    public class Button
    {
        //The size of the button is set in the constructor based on the text size.
        //If the text is changed to be bigger the button won't grow.

        public Texture2D Texture;

        /// <summary>
        /// The bounds of the button
        /// </summary>
        public Rectangle Rect;

        /// <summary>
        /// The color of the button
        /// </summary>
        public Color Color;

        public bool Visible = true;

        public string Text;
        public SpriteFont Font;
        public Color TextColor;
        public Vector2 TextPosition;
        public event EventHandler Click;

        private static readonly int textXOffset = 10;
        private static readonly int textYOffset = 6;

        public Button(Texture2D texture, Vector2 location, SpriteFont font, string text, Color buttonColor = default, Color txtColor = default)
        {
            Texture = texture;
            Color = buttonColor == default ? Color.Orange : buttonColor;

            Font = font;
            Text = text;
            TextColor = txtColor == default ? Color.Red : buttonColor;
            SetTextLocation(location);

            var tSize = Font.MeasureString(Text);
            Rect = new Rectangle((int)location.X, (int)location.Y, (int)tSize.X + 2 * textXOffset, (int)tSize.Y + 2 * textYOffset);
        }

        public void ClickButton()
        {
            if (!Visible) return;

            Click?.Invoke(null, EventArgs.Empty);
        }

        public bool ContainsPoint(Vector2 point)
        {
            return Visible && Rect.Contains(point);
        }

        public void Draw(SpriteBatch sb)
        {
            if (!Visible) return;

            sb.Draw(Texture, Rect, Color);
            if(Text != null && Font != null)
            {
                sb.DrawString(Font, Text, TextPosition, TextColor);
            }
        }

        public void SetButtonLocation(Vector2 location)
        {
            Rect.X = (int)location.X;
            Rect.Y = (int)location.Y;
            SetTextLocation(location);
        }

        private void SetTextLocation(Vector2 buttonLocation)
        {
            TextPosition = new Vector2(buttonLocation.X + textXOffset, buttonLocation.Y + textYOffset);
        }

    }
}
