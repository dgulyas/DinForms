using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace HoleGame.Common
{
    public class Button
    {
        //The size of the button is set in the constructor based on the text size.
        //If the text is changed to be bigger the button won't grow.
        //TODO: Use a Text class here instead of storing a string.

        public Texture2D Texture;

        public Rectangle Rect;
        public Color Color;
        public bool Visible = true;

        public string Text;
        public SpriteFont Font;
        public Color TextColor;
        public Vector2 TextPosition;

        public event EventHandler Click;

        private static readonly int textXOffset = 10;
        private static readonly int textYOffset = 6;

        public Button(string text, Vector2 location, Texture2D texture = default, SpriteFont font = default, Color buttonColor = default, Color txtColor = default)
        {
            Texture = texture == default ? Resources.Square : texture;
            Color = buttonColor == default ? Resources.DefaultColor : buttonColor;

            Font = font == default ? Resources.Font : font;
            Text = text;
            TextColor = txtColor == default ? Resources.DefaultBackgroundColor : buttonColor;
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
