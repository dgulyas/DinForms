using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace HoleGame.Common
{
    internal class Button
    {
        //The size of the button is set in the constructor.
        //If the text is changed to be bigger the button won't grow.

        private Texture2D _texture;
        private Rectangle _rectangle;
        private Color _color;

        private SpriteFont _font;
        private string _text;
        private Color _textColor;
        private Vector2 _textPosition;
        public event EventHandler Click;

        private static int textXOffset = 10;
        private static int textYOffset = 6;

        public Button(Texture2D texture, Vector2 location, SpriteFont font, string text, Color buttonColor = default, Color txtColor = default)
        {
            _texture = texture;
            _color = buttonColor == default ? Color.Orange : buttonColor;

            _font = font;
            _text = text;
            _textColor = txtColor == default ? Color.Red : buttonColor;
            _textPosition = new Vector2(location.X + textXOffset, location.Y + textYOffset);

            var x = _font.MeasureString(_text);
            _rectangle = new Rectangle((int)location.X, (int)location.Y, (int)x.X + 2 * textXOffset, (int)x.Y + 2 * textYOffset);
        }

        public void ClickButton()
        {
            Click?.Invoke(null, null);
        }

        public bool ContainsPoint(Vector2 point)
        {
            return _rectangle.Contains(point);
        }

        public void SetText(string text)
        {
            _text = text;
        }

        public void Draw(SpriteBatch sb)
        {
            sb.Draw(_texture, _rectangle, _color);
            if(_text != null && _font != null)
            {
                sb.DrawString(_font, _text, _textPosition, _textColor);
            }
        }

        public int GetHeight()
        {
            return _rectangle.Height;
        }

        public int GetWidth()
        {
            return _rectangle.Width;
        }
    }
}
